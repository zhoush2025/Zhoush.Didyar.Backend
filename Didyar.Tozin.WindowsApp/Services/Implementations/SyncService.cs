using Didyar.Tozin.WindowsApp.Data;
using Didyar.Tozin.WindowsApp.Models.Api;
using Didyar.Tozin.WindowsApp.Models.Common;
using Didyar.Tozin.WindowsApp.Models.Sync;
using Didyar.Tozin.WindowsApp.Models.VehicleTypes;
using Didyar.Tozin.WindowsApp.Services.Interfaces;
using System.Globalization;
using Didyar.Tozin.WindowsApp.Models.Weighings;
using System.Diagnostics;

namespace Didyar.Tozin.WindowsApp.Services.Implementations;

public sealed class SyncService : ISyncService
{
	private const string LastSyncKey = "LastSyncUtc";
	private const string NeedLoginText = "برای ارتباط با سرور ابتدا باید دوباره وارد شوید.";
	private const string OfflineText = "ارتباط با سرور برقرار نیست.";

	private readonly IApiService _api;
	private readonly IStationService _stations;
	private readonly IVehicleTypeService _vehicleTypes;
	private readonly IBasicDataService _basicData;
	private readonly ILocalSyncStore _store;
	private readonly AuthSession _session;
	private readonly ILocalWeighingStore _weighings;

	public SyncService(
		IApiService api,
		IStationService stations,
		IVehicleTypeService vehicleTypes,
		IBasicDataService basicData,
		ILocalSyncStore store,
		AuthSession session,
		ILocalWeighingStore weighings)
	{
		_api = api;
		_stations = stations;
		_vehicleTypes = vehicleTypes;
		_basicData = basicData;
		_store = store;
		_session = session;
		_weighings = weighings;
	}

	public int GetPendingCount() => _store.GetPendingCount();

	public DateTime? GetLastSyncUtc() =>
		DateTime.TryParse(_store.GetMeta(LastSyncKey), CultureInfo.InvariantCulture,
			DateTimeStyles.RoundtripKind, out var value) ? value : null;

	public void MarkSyncedNow() => _store.SetMeta(LastSyncKey, DateTime.UtcNow.ToString("o"));

	// ───────────────────────── ارسال ─────────────────────────

	public async Task<SyncOutcome> PushBasicDataAsync(CancellationToken ct = default)
	{
		if (!_session.IsAuthenticated)
			return SyncOutcome.Fail(NeedLoginText);

		var pending = await LocalDatabase.SafeReadAsync(() => _store.GetPendingBasicData());
		if (pending is null)
			return SyncOutcome.Fail("خواندن اطلاعات از دیتابیس محلی ممکن نشد.");
		if (pending.Count == 0)
			return SyncOutcome.Done("مورد ارسال‌نشده‌ای وجود ندارد.");

		var sent = 0;
		var errors = new List<string>();

		foreach (var row in pending)
		{
			var request = new BasicDataCreateRequest
			{
				Text = row.Item.Text,
				Code = string.Empty,
				GroupKey = row.GroupKey,
				IsPublic = false
			};

			var result = await _api.PostAsync<BasicDataCreateRequest, Guid>("BasicData/Create", request, ct);

			if (result.IsSuccess && result.Data != Guid.Empty)
			{
				sent++;
				var serverId = result.Data;
				var marked = await LocalDatabase.SafeWriteAsync(() => _store.ReplaceBasicDataId(row.Item.Id, serverId));
				if (!marked)
					errors.Add($"«{row.Item.Text}»: ارسال شد ولی وضعیت آن در دیتابیس محلی به‌روز نشد.");
			}
			else if (result.IsNetworkError)
			{
				return SyncOutcome.Offline(sent > 0 ? $"{sent} مورد ارسال شد، سپس ارتباط قطع شد." : OfflineText);
			}
			else
			{
				errors.Add($"«{row.Item.Text}»: {result.GetErrorText()}");
			}
		}

		return BuildPushOutcome(sent, errors);
	}

	public async Task<SyncOutcome> PushVehicleTypesAsync(CancellationToken ct = default)
	{
		if (!_session.IsAuthenticated)
			return SyncOutcome.Fail(NeedLoginText);

		var pending = await LocalDatabase.SafeReadAsync(() => _store.GetPendingVehicleTypes());
		if (pending is null)
			return SyncOutcome.Fail("خواندن اطلاعات از دیتابیس محلی ممکن نشد.");
		if (pending.Count == 0)
			return SyncOutcome.Done("مورد ارسال‌نشده‌ای وجود ندارد.");

		var sent = 0;
		var errors = new List<string>();

		foreach (var item in pending)
		{
			var request = new VehicleTypeCreateRequest { Title = item.Title, TozinPrice = item.TozinPrice };
			var result = await _api.PostAsync<VehicleTypeCreateRequest, Guid>("VehicleType/Create", request, ct);

			if (result.IsSuccess && result.Data != Guid.Empty)
			{
				sent++;
				var serverId = result.Data;
				var marked = await LocalDatabase.SafeWriteAsync(() => _store.ReplaceVehicleTypeId(item.VehicleTypeId, serverId));
				if (!marked)
					errors.Add($"«{item.Title}»: ارسال شد ولی وضعیت آن در دیتابیس محلی به‌روز نشد.");
			}
			else if (result.IsNetworkError)
			{
				return SyncOutcome.Offline(sent > 0 ? $"{sent} مورد ارسال شد، سپس ارتباط قطع شد." : OfflineText);
			}
			else
			{
				errors.Add($"«{item.Title}»: {result.GetErrorText()}");
			}
		}

		return BuildPushOutcome(sent, errors);
	}

	private static SyncOutcome BuildPushOutcome(int sent, List<string> errors)
	{
		if (errors.Count == 0)
			return SyncOutcome.Done($"{sent} مورد با موفقیت ارسال شد.");

		var detail = errors[0] + (errors.Count > 1 ? $" (و {errors.Count - 1} خطای دیگر)" : string.Empty);

		return sent > 0
			? SyncOutcome.Warning($"{sent} مورد ارسال شد؛ {errors.Count} مورد ناموفق. {detail}")
			: SyncOutcome.Fail(detail);
	}

	// ───────────────────────── دریافت ─────────────────────────
	// سرویس‌های زیر در صورت موفقیت خودشان نتیجه را در دیتابیس لوکال ذخیره می‌کنند.

	public async Task<SyncOutcome> PullStationsAsync(CancellationToken ct = default)
	{
		if (!_session.IsAuthenticated)
			return SyncOutcome.Fail(NeedLoginText);

		var result = await _stations.GetStationsAsync(pageSize: 1000, ct: ct);
		return Evaluate(result, result.Data?.Data.Count ?? 0, "ایستگاه");
	}

	public async Task<SyncOutcome> PullVehicleTypesAsync(CancellationToken ct = default)
	{
		if (!_session.IsAuthenticated)
			return SyncOutcome.Fail(NeedLoginText);

		var result = await _vehicleTypes.GetVehicleTypesAsync(pageSize: 1000, ct: ct);
		return Evaluate(result, result.Data?.Data.Count ?? 0, "نوع وسیله");
	}

	public async Task<SyncOutcome> PullBasicDataAsync(CancellationToken ct = default)
	{
		if (!_session.IsAuthenticated)
			return SyncOutcome.Fail(NeedLoginText);

		var total = 0;
		foreach (var group in BasicDataTypes.All)
		{
			var result = await _basicData.GetItemsAsync(group, ct);
			var outcome = Evaluate(result, result.Data?.Count ?? 0, "تعریف پایه");
			if (outcome.Status != SyncStepStatus.Done)
				return outcome;

			total += result.Data?.Count ?? 0;
		}

		return SyncOutcome.Done($"{total} تعریف پایه دریافت شد.");
	}

	// ───────────────────────── توزین‌ها ─────────────────────────

	private const string DeviceIdKey = "DeviceId";
	private const string CursorKeyPrefix = "WeighingServerVersion";
	private const int PushBatchSize = 50;
	private const int InitialDownloadDays = 30;
	private const int VersionOverlap = 100;       // طبق مستندات سرور: برای جانیفتادن رکوردهای هم‌زمان
	private const int OfflineCooldownMs = 30_000;

	// سرویس Transient است؛ قفل و زمان قطعی باید static باشند تا بین نمونه‌ها مشترک بماند
	private static readonly SemaphoreSlim WeighingLock = new(1, 1);
	private static long _offlineUntilTick;

	private sealed record CoreResult(SyncOutcome Outcome, int Changed);

	private string CursorKey => $"{CursorKeyPrefix}:{_session.User?.CompanyId}";

	private static bool InOfflineCooldown => Environment.TickCount64 < Interlocked.Read(ref _offlineUntilTick);

	private static SyncOutcome NetworkDown(string message)
	{
		Interlocked.Exchange(ref _offlineUntilTick, Environment.TickCount64 + OfflineCooldownMs);
		return SyncOutcome.Offline(message);
	}

	private Guid GetDeviceId()
	{
		if (Guid.TryParse(_store.GetMeta(DeviceIdKey), out var id))
			return id;

		id = Guid.NewGuid();
		_store.SetMeta(DeviceIdKey, id.ToString());
		return id;
	}

	// ───── مرحله‌های فرم همگام‌سازی ─────

	public Task<SyncOutcome> PushWeighingsAsync(CancellationToken ct = default) =>
		RunLockedAsync(PushWeighingsCoreAsync, ct);

	public Task<SyncOutcome> PushWeighingImagesAsync(CancellationToken ct = default) =>
		RunLockedAsync(PushImagesCoreAsync, ct);

	public Task<SyncOutcome> PullWeighingsAsync(CancellationToken ct = default) =>
		RunLockedAsync(PullWeighingsCoreAsync, ct);

	private async Task<SyncOutcome> RunLockedAsync(Func<CancellationToken, Task<CoreResult>> core, CancellationToken ct)
	{
		if (!_session.IsAuthenticated)
			return SyncOutcome.Fail(NeedLoginText);

		await WeighingLock.WaitAsync(ct);
		try { return (await core(ct)).Outcome; }
		finally { WeighingLock.Release(); }
	}

	// ───── اجرای پس‌زمینه ─────

	public async Task<int> SyncWeighingsQuietlyAsync(CancellationToken ct = default)
	{
		if (!_session.IsAuthenticated || InOfflineCooldown)
			return 0;

		try
		{
			await WeighingLock.WaitAsync(ct);
			try
			{
				if (InOfflineCooldown)
					return 0;

				var changed = 0;

				var push = await PushWeighingsCoreAsync(ct);
				changed += push.Changed;
				if (push.Outcome.NetworkDown)
					return changed;

				var images = await PushImagesCoreAsync(ct);
				if (images.Outcome.NetworkDown)
					return changed;

				var pull = await PullWeighingsCoreAsync(ct);
				return changed + pull.Changed;
			}
			finally
			{
				WeighingLock.Release();
			}
		}
		catch (Exception ex)
		{
			Debug.WriteLine($"[WeighingSync] quiet sync failed: {ex}");
			return 0;
		}
	}

	// ───── ارسال Snapshot ها ─────

	private async Task<CoreResult> PushWeighingsCoreAsync(CancellationToken ct)
	{
		var pending = await LocalDatabase.SafeReadAsync(() => _weighings.GetPendingWeighings());
		if (pending is null)
			return new(SyncOutcome.Fail("خواندن اطلاعات از دیتابیس محلی ممکن نشد."), 0);
		if (pending.Count == 0)
			return new(SyncOutcome.Done("مورد ارسال‌نشده‌ای وجود ندارد."), 0);

		var deviceId = await LocalDatabase.SafeReadAsync(GetDeviceId);
		if (deviceId == Guid.Empty)
			return new(SyncOutcome.Fail("ساخت شناسه‌ی ایستگاه در دیتابیس محلی ممکن نشد."), 0);

		var synced = 0;
		var moved = 0;
		var errors = new List<string>();

		foreach (var chunk in pending.Chunk(PushBatchSize))
		{
			var sentById = chunk.ToDictionary(w => w.WeighingId);
			var request = new WeighingSyncRequest { DeviceId = deviceId, Items = chunk.Select(ToSyncItem).ToList() };

			var response = await _api.PostAsync<WeighingSyncRequest, WeighingSyncResponse>("Weighing/Sync", request, ct);

			if (response.IsNetworkError)
			{
				var text = synced > 0 ? $"{synced} توزین ارسال شد، سپس ارتباط قطع شد." : OfflineText;
				return new(NetworkDown(text), synced);
			}

			if (!response.IsSuccess || response.Data is null)
			{
				errors.Add(response.GetErrorText());
				continue;
			}

			foreach (var result in response.Data.Results)
			{
				if (!sentById.TryGetValue(result.WeighingId, out var sent))
					continue;

				if (result.Result != WeighingSyncResultStatus.Rejected)
				{
					if (result.Current is { } current)
					{
						await LocalDatabase.SafeWriteAsync(() => _weighings.ApplyServerItem(current, sent.UpdatedAt));

						// وزن‌گیری‌هایی که سرور تصویرشان را دارد دوباره ارسال نمی‌شوند
						var alreadyOnServer = sent.Passes.Select(p => p.PassId)
							.Except(result.MissingImagePassIds).ToList();
						await LocalDatabase.SafeWriteAsync(() => _weighings.MarkImagesUploaded(alreadyOnServer));
					}

					synced++;
				}
				else if (result.ErrorCode == "StatusLocked" && result.Current is { } locked)
				{
					// توزین در ایستگاه دیگری بسته شده؛ وزن‌گیری‌های جدید ما گم نمی‌شوند و به توزین موقت جدید می‌روند
					var newId = await LocalDatabase.SafeReadAsync(() => _weighings.DetachAndApply(locked));
					if (newId is not null)
						moved++;
				}
				else
				{
					errors.Add($"{sent.PlateDisplay}: {result.ErrorMessage ?? result.ErrorCode}");
				}
			}
		}

		var changed = synced + moved;

		if (errors.Count == 0 && moved == 0)
			return new(SyncOutcome.Done($"{synced} توزین ارسال شد."), changed);

		var parts = new List<string> { $"{synced} توزین ارسال شد." };
		if (moved > 0)
			parts.Add($"{moved} توزین در ایستگاه دیگری بسته شده بود و وزن‌گیری‌های جدید به توزین موقت جدید منتقل شد.");
		if (errors.Count > 0)
			parts.Add(errors[0] + (errors.Count > 1 ? $" (و {errors.Count - 1} خطای دیگر)" : string.Empty));

		var message = string.Join(" ", parts);
		return new(synced > 0 || moved > 0 ? SyncOutcome.Warning(message) : SyncOutcome.Fail(message), changed);
	}

	private static WeighingSyncItem ToSyncItem(Weighing w) => new()
	{
		WeighingId = w.WeighingId,
		Status = w.Status,
		PlateP1 = w.PlateP1,
		PlateP2 = w.PlateP2,
		PlateP3 = w.PlateP3,
		PlateP4 = w.PlateP4,
		DriverName = w.DriverName,
		DriverPhone = w.DriverPhone,
		CompanyName = w.CompanyName,
		VehicleTypeId = w.VehicleTypeId,
		VehicleTypeTitle = w.VehicleTypeTitle,
		ReceiptNumber = w.ReceiptNumber,
		Serial = w.Serial,
		AmountToman = w.AmountToman,
		Payment = w.Payment,
		OperatorName = w.OperatorName,
		CreatedAt = w.CreatedAt,
		UpdatedAt = w.UpdatedAt,
		CompletedAt = w.CompletedAt,
		Passes = w.Passes.OrderBy(p => p.Sequence).Select(p => new WeighingSyncPass
		{
			PassId = p.PassId,
			Sequence = p.Sequence,
			Kind = p.Kind,
			WeightKg = p.WeightKg,
			CargoTypeId = p.CargoTypeId,
			CargoTypeText = p.CargoTypeText,
			StationId = p.StationId,
			StationName = p.StationName,
			MeasuredAt = p.MeasuredAt,
			OperatorName = p.OperatorName,
			IsManual = p.IsManual,
			RawData = p.RawData,
			HasImage = p.HasImage
		}).ToList()
	};

	// ───── ارسال تصاویر ─────

	private async Task<CoreResult> PushImagesCoreAsync(CancellationToken ct)
	{
		var refs = await LocalDatabase.SafeReadAsync(() => _weighings.GetPendingImageRefs());
		if (refs is null)
			return new(SyncOutcome.Fail("خواندن اطلاعات از دیتابیس محلی ممکن نشد."), 0);
		if (refs.Count == 0)
			return new(SyncOutcome.Done("تصویر ارسال‌نشده‌ای وجود ندارد."), 0);

		var sent = 0;
		var errors = new List<string>();

		foreach (var item in refs)
		{
			var base64 = await LocalDatabase.SafeReadAsync(() => _weighings.GetPassImage(item.PassId));
			if (string.IsNullOrEmpty(base64))
				continue;

			var request = new UploadPassImageRequest
			{
				WeighingId = item.WeighingId,
				PassId = item.PassId,
				ImageBase64 = base64
			};

			var result = await _api.PostAsync<UploadPassImageRequest, bool>("Weighing/UploadPassImage", request, ct);

			if (result.IsSuccess && result.Data)
			{
				sent++;
				await LocalDatabase.SafeWriteAsync(() => _weighings.MarkImagesUploaded(new[] { item.PassId }));
			}
			else if (result.IsNetworkError)
			{
				var text = sent > 0 ? $"{sent} تصویر ارسال شد، سپس ارتباط قطع شد." : OfflineText;
				return new(NetworkDown(text), sent);
			}
			else if (result.StatusCode == ResponseStatusCode.BadRequest)
			{
				// تصویر نامعتبر/بزرگ؛ تلاش دوباره فایده ندارد (نسخه‌ی محلی می‌ماند)
				errors.Add(result.GetErrorText());
				await LocalDatabase.SafeWriteAsync(() => _weighings.MarkImagesUploaded(new[] { item.PassId }));
			}
			else
			{
				errors.Add(result.GetErrorText());   // مثلاً 404: بعد از Sync بعدی دوباره تلاش می‌شود
			}
		}

		if (errors.Count == 0)
			return new(SyncOutcome.Done($"{sent} تصویر ارسال شد."), 0);

		var message = $"{sent} تصویر ارسال شد؛ {errors.Count} مورد ناموفق. {errors[0]}";
		return new(sent > 0 ? SyncOutcome.Warning(message) : SyncOutcome.Fail(message), 0);
	}

	// ───── دریافت تغییرات سرور ─────

	private async Task<CoreResult> PullWeighingsCoreAsync(CancellationToken ct)
	{
		var cursorText = await LocalDatabase.SafeReadAsync(() => _store.GetMeta(CursorKey));
		_ = long.TryParse(cursorText, NumberStyles.None, CultureInfo.InvariantCulture, out var cursor);

		var after = Math.Max(0, cursor - VersionOverlap);
		var createdFrom = cursor == 0 ? DateTime.UtcNow.AddDays(-InitialDownloadDays) : (DateTime?)null;
		var newCursor = cursor;
		var changed = 0;

		while (true)
		{
			var request = new GetWeighingChangesRequest { AfterVersion = after, CreatedFrom = createdFrom, PageSize = 200 };
			var result = await _api.PostAsync<GetWeighingChangesRequest, GetWeighingChangesResponse>(
				"Weighing/GetChanges", request, ct);

			if (result.IsNetworkError)
				return new(NetworkDown(OfflineText), changed);
			if (!result.IsSuccess || result.Data is null)
				return new(SyncOutcome.Fail(result.GetErrorText()), changed);

			foreach (var item in result.Data.Items)
			{
				var applied = await LocalDatabase.SafeReadAsync<bool?>(() => _weighings.ApplyPulledItem(item));

				// خطای دیتابیس: نشانگر جلو نمی‌رود تا دفعه‌ی بعد دوباره دریافت شود
				if (applied is null)
					return new(SyncOutcome.Fail("ذخیره‌ی توزین‌های دریافتی در دیتابیس محلی ممکن نشد."), changed);

				if (applied == true)
					changed++;
			}

			newCursor = Math.Max(newCursor, result.Data.LastVersion);

			if (!result.Data.HasMore || result.Data.LastVersion <= after)
				break;

			after = result.Data.LastVersion;
		}

		await LocalDatabase.SafeWriteAsync(() =>
			_store.SetMeta(CursorKey, newCursor.ToString(CultureInfo.InvariantCulture)));

		var text = changed > 0
			? $"{changed} توزین جدید یا تغییرکرده از سرور دریافت شد."
			: "توزین جدیدی در سرور نیست.";
		return new(SyncOutcome.Done(text), changed);
	}

	private static SyncOutcome Evaluate<T>(ApiResponse<T> result, int count, string what)
	{
		// اگر سرویس به‌خاطر قطعی از لوکال جواب داده باشد، دریافت واقعی انجام نشده است
		if (result.IsFromLocal || result.IsNetworkError)
			return SyncOutcome.Offline(OfflineText);

		if (!result.IsSuccess)
			return SyncOutcome.Fail(result.GetErrorText());

		return SyncOutcome.Done($"{count} {what} دریافت شد.");
	}
}