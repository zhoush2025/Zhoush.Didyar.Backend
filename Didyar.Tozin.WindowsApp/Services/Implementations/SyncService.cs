using Didyar.Tozin.WindowsApp.Data;
using Didyar.Tozin.WindowsApp.Models.Api;
using Didyar.Tozin.WindowsApp.Models.Common;
using Didyar.Tozin.WindowsApp.Models.Sync;
using Didyar.Tozin.WindowsApp.Models.VehicleTypes;
using Didyar.Tozin.WindowsApp.Services.Interfaces;
using System.Globalization;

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

	public SyncService(
		IApiService api,
		IStationService stations,
		IVehicleTypeService vehicleTypes,
		IBasicDataService basicData,
		ILocalSyncStore store,
		AuthSession session)
	{
		_api = api;
		_stations = stations;
		_vehicleTypes = vehicleTypes;
		_basicData = basicData;
		_store = store;
		_session = session;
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