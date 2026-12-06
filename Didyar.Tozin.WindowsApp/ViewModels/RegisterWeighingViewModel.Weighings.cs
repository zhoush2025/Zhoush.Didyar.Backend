using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Didyar.Tozin.WindowsApp.Helpers;
using Didyar.Tozin.WindowsApp.Models.Common;
using Didyar.Tozin.WindowsApp.Models.Enums;
using Didyar.Tozin.WindowsApp.Models.Weighings;
using Didyar.Tozin.WindowsApp.Services.Interfaces;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Windows.Threading;

namespace Didyar.Tozin.WindowsApp.ViewModels;

/// <summary>ثبت موقت/نهایی توزین، لیست انتظار و تجمیع بر اساس پلاک.</summary>
public partial class RegisterWeighingViewModel
{
	private readonly IWeighingService _weighings;
	private readonly ISyncService _sync;

	/// <summary>هنگام پر کردن فرم از روی یک توزین باز، تغییرات پلاک نباید جستجوی خودکار را فعال کنند.</summary>
	private bool _isApplyingWeighing;

	/// <summary>پلاکی که کاربر گفته «توزین جدا بساز»؛ برای آن دیگر تجمیع خودکار انجام نمی‌شود.</summary>
	private string? _detachedPlateKey;

	// ───────────────────────── وضعیت ─────────────────────────

	public ObservableCollection<OpenWeighingItem> OpenWeighings { get; } = new();

	/// <summary>خلاصه‌ی وزن‌های قبلیِ توزین بازی که فرم به آن وصل شده است.</summary>
	public ObservableCollection<string> ActivePassLines { get; } = new();

	[ObservableProperty] private bool _hasOpenWeighings;
	[ObservableProperty] private int _openWeighingCount;
	
	/// <summary>توزین بازی که وزن جدید به آن اضافه می‌شود؛ null یعنی توزین جدید ساخته می‌شود.</summary>
	[ObservableProperty]
	[NotifyPropertyChangedFor(nameof(HasActiveWeighing))]
	[NotifyPropertyChangedFor(nameof(CargoLabel))]
	[NotifyPropertyChangedFor(nameof(NetPreviewText))]
	private Weighing? _activeWeighing;

	public bool HasActiveWeighing => ActiveWeighing is not null;

	public string CargoLabel => HasActiveWeighing
		? "نوع بار (جابه‌جاشده از توزین قبلی)"
		: "نوع بار";

	[ObservableProperty]
	[NotifyCanExecuteChangedFor(nameof(SaveTemporaryCommand))]
	[NotifyCanExecuteChangedFor(nameof(SaveFinalCommand))]
	[NotifyCanExecuteChangedFor(nameof(FinalizeActiveCommand))]
	[NotifyCanExecuteChangedFor(nameof(CancelActiveCommand))]
	private bool _isSaving;

	/// <summary>پیام نتیجه‌ی آخرین عملیات (موفقیت یا خطا) بالای فرم.</summary>
	/// <summary>پیام نتیجه‌ی آخرین عملیات (موفقیت یا خطا).</summary>
	[ObservableProperty]
	[NotifyPropertyChangedFor(nameof(HasNotice))]
	[NotifyPropertyChangedFor(nameof(HasSuccessNotice))]
	[NotifyPropertyChangedFor(nameof(HasErrorNotice))]
	private string? _notice;

	[ObservableProperty]
	[NotifyPropertyChangedFor(nameof(HasSuccessNotice))]
	[NotifyPropertyChangedFor(nameof(HasErrorNotice))]
	private bool _noticeIsError;

	public bool HasNotice => !string.IsNullOrWhiteSpace(Notice);

	/// <summary>پیام موفقیت: بالای فرم نمایش داده می‌شود.</summary>
	public bool HasSuccessNotice => HasNotice && !NoticeIsError;

	/// <summary>پیام خطا: پایین فرم، کنار دکمه‌ها نمایش داده می‌شود.</summary>
	public bool HasErrorNotice => HasNotice && NoticeIsError;

	private void SetNotice(string message, bool isError)
	{
		NoticeIsError = isError;
		Notice = message;
	}

	/// <summary>اختلاف وزن فعلی با آخرین وزن ثبت‌شده‌ی توزین باز (پیش‌نمایش زنده).</summary>
	public string? NetPreviewText
	{
		get
		{
			if (ActiveWeighing?.Passes.MaxBy(p => p.Sequence) is not { } last || CurrentWeight is not { } weight)
				return null;

			var delta = weight - last.WeightKg;
			return delta == 0
				? "وزن فعلی با وزن قبلی برابر است."
				: $"اختلاف با وزن قبلی: {FormatKg(Math.Abs(delta))} کیلوگرم ({(delta > 0 ? "بارگیری" : "تخلیه")})";
		}
	}

	partial void OnCurrentWeightChanged(decimal? value) => OnPropertyChanged(nameof(NetPreviewText));

	// ───────────────────────── پلاک ← پیدا کردن توزین باز ─────────────────────────

	private string? CurrentPlateKey =>
		PlateHelper.IsComplete(PlateP1, PlateP2, PlateP3, PlateP4)
			? PlateHelper.ToKey(PlateP1, PlateP2, PlateP3, PlateP4)
			: null;

	partial void OnPlateP1Changed(string value) => OnPlateChanged();
	partial void OnPlateP2Changed(string value) => OnPlateChanged();
	partial void OnPlateP3Changed(string value) => OnPlateChanged();
	partial void OnPlateP4Changed(string value) => OnPlateChanged();

	private void OnPlateChanged()
	{
		if (_isApplyingWeighing)
			return;

		_ = SyncActiveWithPlateAsync();
	}

	private async Task SyncActiveWithPlateAsync()
	{
		var key = CurrentPlateKey;

		if (_detachedPlateKey is not null && key != _detachedPlateKey)
			_detachedPlateKey = null;

		// پلاک ناقص یا عوض‌شده: اتصال قبلی معتبر نیست
		if (key is null)
		{
			SetActive(null);
			return;
		}

		if (ActiveWeighing?.PlateKey == key || key == _detachedPlateKey)
			return;

		try
		{
			var found = await _weighings.FindOpenByPlateAsync(key);

			// در این فاصله پلاک عوض شده یا پنجره بسته شده
			if (_isClosed || key != CurrentPlateKey)
				return;

			SetActive(found);
			if (found is not null)
				ApplyHeaderToForm(found, overwrite: false);
		}
		catch (Exception ex)
		{
			Debug.WriteLine($"[Weighing] plate lookup failed: {ex}");
		}
	}

	private void SetActive(Weighing? weighing)
	{
		ActiveWeighing = weighing;
		ActivePassLines.Clear();

		if (weighing is null)
			return;

		foreach (var p in weighing.Passes.OrderBy(p => p.Sequence))
		{
			var cargo = string.IsNullOrWhiteSpace(p.CargoTypeText) ? string.Empty : $"  —  {p.CargoTypeText}";
			ActivePassLines.Add(
				$"{p.Sequence}) {KindText(p.Kind)}  —  {FormatKg(p.WeightKg)} کیلوگرم  —  " +
				$"{p.MeasuredAt.ToLocalTime().ToString("HH:mm", CultureInfo.InvariantCulture)}{cargo}");
		}

		// پیشنهاد نوع وزن بعدی: عکس آخرین وزن (اپراتور می‌تواند عوض کند)
		if (!IsEmptyWeight && !IsLoadedWeight && weighing.Passes.MaxBy(p => p.Sequence) is { } last)
		{
			if (last.Kind == WeightKind.Empty)
				IsLoadedWeight = true;
			else
				IsEmptyWeight = true;
		}
	}

	/// <summary>اطلاعات سطح توزین (راننده، شرکت، نوع وسیله، مبلغ و ...) را در فرم می‌گذارد.</summary>
	private void ApplyHeaderToForm(Weighing w, bool overwrite)
	{
		var amountWasEmpty = string.IsNullOrWhiteSpace(AmountText);

		if (overwrite || string.IsNullOrWhiteSpace(DriverName)) DriverName = w.DriverName;
		if (overwrite || string.IsNullOrWhiteSpace(DriverPhone)) DriverPhone = w.DriverPhone;
		if (overwrite || SelectedCompany is null) SelectCompanyByName(w.CompanyName, overwrite);
		if (overwrite || string.IsNullOrWhiteSpace(ReceiptNumber)) ReceiptNumber = w.ReceiptNumber;
		if (overwrite || string.IsNullOrWhiteSpace(Serial)) Serial = w.Serial;

		if ((overwrite || SelectedVehicleType is null) && w.VehicleTypeId is { } vehicleTypeId)
		{
			var vehicleType = VehicleTypes.FirstOrDefault(v => v.VehicleTypeId == vehicleTypeId);
			if (vehicleType is not null)
				SelectedVehicleType = vehicleType; // مبلغ را با قیمت نوع وسیله پر می‌کند؛ پایین‌تر با مبلغ ثبت‌شده جایگزین می‌شود
		}

		if (w.AmountToman > 0 && (overwrite || amountWasEmpty))
			AmountText = w.AmountToman.ToString(CultureInfo.InvariantCulture);

		if (overwrite || (!IsPaid && !IsUnpaid))
		{
			IsPaid = w.Payment == PaymentState.Paid;
			IsUnpaid = w.Payment == PaymentState.Unpaid;
		}
	}

	/// <summary>شرکت ثبت‌شده در توزین را در دراپ‌داون انتخاب می‌کند؛ اگر در لیست نبود (داده‌ی قدیمی)، موقتاً به لیست اضافه می‌شود.</summary>
	private void SelectCompanyByName(string? name, bool overwrite)
	{
		name = name?.Trim();

		if (string.IsNullOrEmpty(name))
		{
			if (overwrite)
				SelectedCompany = null;
			return;
		}

		var found = Companies.FirstOrDefault(c =>
			string.Equals(c.Text?.Trim(), name, StringComparison.OrdinalIgnoreCase));

		if (found is null)
		{
			found = new BasicDataItem { Id = Guid.Empty, Text = name };
			Companies.Add(found);
		}

		SelectedCompany = found;
	}

	// ───────────────────────── لیست انتظار ─────────────────────────

	private async Task RefreshOpenWeighingsAsync()
	{
		try
		{
			var list = await _weighings.GetOpenAsync();
			if (_isClosed)
				return;

			OpenWeighings.Clear();
			foreach (var w in list)
				OpenWeighings.Add(new OpenWeighingItem(w));

			OpenWeighingCount = list.Count;
			HasOpenWeighings = list.Count > 0;
		}
		catch (Exception ex)
		{
			Debug.WriteLine($"[Weighing] load open list failed: {ex}");
		}
	}

	// ───────────────────────── همگام‌سازی زنده با سایر ایستگاه‌ها ─────────────────────────

	
	private readonly DispatcherTimer _liveTimer = new() { Interval = TimeSpan.FromSeconds(10) };
	private bool _isLiveSyncing;

	private void StartLiveSync()
	{
		if (_liveTimer.IsEnabled || _isClosed)
			return;

		_liveTimer.Tick += async (_, _) => await LiveSyncAsync();
		_liveTimer.Start();
		_ = LiveSyncAsync();
	}

	/// <summary>ارسال معوقه‌ها و دریافت تغییرات سایر ایستگاه‌ها؛ آفلاین یا بدون توکن بی‌صدا هیچ کاری نمی‌کند.</summary>
	private async Task LiveSyncAsync()
	{
		if (_isLiveSyncing || _isClosed || IsSaving)
			return;

		_isLiveSyncing = true;
		try
		{
			var changed = await _sync.SyncWeighingsQuietlyAsync();
			if (changed <= 0 || _isClosed || IsSaving)
				return;

			await RefreshOpenWeighingsAsync();
			RefreshActiveFromList();
		}
		catch (Exception ex)
		{
			Debug.WriteLine($"[Weighing] live sync failed: {ex}");
		}
		finally
		{
			_isLiveSyncing = false;
		}
	}

	/// <summary>اگر توزین بازِ متصل به فرم در ایستگاه دیگری تغییر کرد یا بسته شد، فرم با آن هماهنگ می‌شود.</summary>
	private void RefreshActiveFromList()
	{
		if (ActiveWeighing is not { } active)
			return;

		var fresh = OpenWeighings.FirstOrDefault(o => o.Weighing.WeighingId == active.WeighingId);

		if (fresh is null)
		{
			SetActive(null);
			SetNotice($"توزین باز پلاک {active.PlateDisplay} در ایستگاه دیگری بسته یا لغو شد.", isError: false);
		}
		else if (fresh.Weighing.Passes.Count != active.Passes.Count)
		{
			SetActive(fresh.Weighing);
		}
	}

	/// <summary>انتخاب یک خودرو از نوار انتظار: فرم با اطلاعات آن پر و وزن بعدی به همان توزین اضافه می‌شود.</summary>
	[RelayCommand]
	private void SelectOpenWeighing(OpenWeighingItem? item)
	{
		if (item is null || IsSaving)
			return;

		var w = item.Weighing;

		_isApplyingWeighing = true;
		try
		{
			ClearForm();
			PlateP1 = w.PlateP1;
			PlateP2 = w.PlateP2;
			PlateP3 = w.PlateP3;
			PlateP4 = w.PlateP4;
		}
		finally
		{
			_isApplyingWeighing = false;
		}

		_detachedPlateKey = null;
		SetActive(w);
		ApplyHeaderToForm(w, overwrite: true);
		Notice = null;
	}

	/// <summary>«توزین جدید (جدا از این)»: برای این پلاک دیگر تجمیع انجام نمی‌شود و یک توزین تازه ساخته می‌شود.</summary>
	[RelayCommand]
	private void StartNewInstead()
	{
		_detachedPlateKey = CurrentPlateKey;
		SetActive(null);
	}

	/// <summary>ویرایش یک توزین موقت از نوار انتظار.</summary>
	[RelayCommand]
	private Task EditOpenWeighing(OpenWeighingItem? item) =>
		item is null ? Task.CompletedTask : EditWeighingAsync(item.Weighing);

	/// <summary>ویرایش توزین بازی که فرم به آن وصل است.</summary>
	[RelayCommand]
	private Task EditActive() =>
		ActiveWeighing is { } w ? EditWeighingAsync(w) : Task.CompletedTask;

	private async Task EditWeighingAsync(Weighing weighing)
	{
		if (IsSaving)
			return;

		var id = weighing.WeighingId;
		var wasActive = ActiveWeighing?.WeighingId == id;

		var ok = _windows.ShowDialog<WeighingEditViewModel>(vm => vm.Configure(weighing));
		if (ok != true)
			return;

		await RefreshOpenWeighingsAsync();

		// اگر همین توزین به فرم وصل بود، فرم با اطلاعات جدید دوباره پر شود
		if (wasActive && OpenWeighings.FirstOrDefault(o => o.Weighing.WeighingId == id) is { } fresh)
			SelectOpenWeighing(fresh);

		SetNotice("تغییرات توزین موقت ذخیره شد.", isError: false);
	}

	// ───────────────────────── ثبت ─────────────────────────

	private bool CanSaveWeighing() => !IsLoading && !IsSaving && SelectedStation is not null;

	private bool CanAct() => !IsSaving;

	[RelayCommand(CanExecute = nameof(CanSaveWeighing))]
	private Task SaveTemporaryAsync() => SavePassAsync(finalize: false);

	[RelayCommand(CanExecute = nameof(CanSaveWeighing))]
	private Task SaveFinalAsync() => SavePassAsync(finalize: true);

	private string? Validate()
	{
		if (SelectedStation is null)
			return "ایستگاه را انتخاب کنید.";
		if (CurrentPlateKey is null)
			return "پلاک خودرو را کامل وارد کنید.";
		if (!IsEmptyWeight && !IsLoadedWeight)
			return "نوع وزن (خالی یا پر) را مشخص کنید.";
		if (IsLoadedWeight && SelectedCargoType is null)
			return "برای وزن پر، نوع بار را انتخاب کنید.";
		if (CurrentWeight is null or <= 0m)
			return "وزن معتبری وجود ندارد؛ ارتباط با باسکول را بررسی کنید یا وزن را دستی وارد کنید.";

		return null;
	}

	private async Task SavePassAsync(bool finalize)
	{
		var error = Validate();
		if (error is not null)
		{
			SetNotice(error, isError: true);
			return;
		}

		var station = SelectedStation!;

		var header = new Weighing
		{
			WeighingId = ActiveWeighing?.WeighingId ?? Guid.Empty,
			PlateKey = CurrentPlateKey!,
			PlateP1 = PlateP1,
			PlateP2 = PlateP2,
			PlateP3 = PlateP3,
			PlateP4 = PlateP4,
			DriverName = DriverName.Trim(),
			DriverPhone = DriverPhone.Trim(),
			CompanyName = SelectedCompany?.Text?.Trim() ?? string.Empty,
			VehicleTypeId = SelectedVehicleType?.VehicleTypeId,
			VehicleTypeTitle = SelectedVehicleType?.Title,
			ReceiptNumber = ReceiptNumber.Trim(),
			Serial = Serial.Trim(),
			AmountToman = long.TryParse(AmountText, NumberStyles.None, CultureInfo.InvariantCulture, out var amount) ? amount : 0,
			Payment = IsPaid ? PaymentState.Paid : IsUnpaid ? PaymentState.Unpaid : PaymentState.Unknown,
			OperatorName = OperatorName
		};

		var pass = new WeighingPass
		{
			Kind = IsLoadedWeight ? WeightKind.Loaded : WeightKind.Empty,
			WeightKg = CurrentWeight!.Value,
			CargoTypeId = SelectedCargoType?.Id,
			CargoTypeText = SelectedCargoType?.Text,
			StationId = station.StationId,
			StationName = station.Name,
			MeasuredAt = DateTime.UtcNow,
			OperatorName = OperatorName,
			IsManual = IsManualWeight,
			RawData = IsManualWeight || string.IsNullOrEmpty(LastRawData) ? null : LastRawData,
			ImageBase64 = CaptureSnapshot?.Invoke()
		};

		await RunAsync(async () =>
		{
			var saved = await _weighings.SavePassAsync(header, pass, finalize);
			return finalize ? BuildFinalNotice(saved) : BuildTemporaryNotice(saved);
		});
	}

	/// <summary>بستن توزین باز بدون وزن جدید (مثلاً خودرو فقط یک‌بار وزن شده و دیگر برنمی‌گردد).</summary>
	[RelayCommand(CanExecute = nameof(CanAct))]
	private async Task FinalizeActiveAsync()
	{
		if (ActiveWeighing is not { } w)
			return;

		var confirmed = _windows.Confirm(
			$"توزین باز پلاک {w.PlateDisplay} بدون وزن جدید نهایی شود؟",
			"نهایی‌کردن توزین",
			DialogKind.Question,
			confirmText: "نهایی‌کردن");

		if (!confirmed)
			return;

		await RunAsync(async () => BuildFinalNotice(await _weighings.FinalizeAsync(w.WeighingId)));
	}

	/// <summary>لغو توزین باز (مثلاً پلاک اشتباه ثبت شده یا خودرو منصرف شده).</summary>
	[RelayCommand(CanExecute = nameof(CanAct))]
	private async Task CancelActiveAsync()
	{
		if (ActiveWeighing is not { } w)
			return;

		var confirmed = _windows.Confirm(
			$"توزین باز پلاک {w.PlateDisplay} لغو شود؟ این کار قابل بازگشت نیست.",
			"لغو توزین",
			DialogKind.Warning,
			confirmText: "لغو توزین");

		if (!confirmed)
			return;

		await RunAsync(async () =>
		{
			await _weighings.CancelAsync(w.WeighingId);
			return $"توزین باز پلاک {w.PlateDisplay} لغو شد.";
		});
	}

	/// <summary>اجرای یک عملیات ثبت: وضعیت «در حال ثبت»، خطا، پاک‌کردن فرم و تازه‌کردن لیست انتظار.</summary>
	private async Task RunAsync(Func<Task<string>> action)
	{
		IsSaving = true;
		try
		{
			var message = await action();
			ClearForm();
			await RefreshOpenWeighingsAsync();
			SetNotice(message, isError: false);
		}
		catch (Exception ex)
		{
			SetNotice($"عملیات انجام نشد: {ex.Message}", isError: true);
			await RefreshOpenWeighingsAsync();
		}
		finally
		{
			IsSaving = false;
		}
	}

	// ───────────────────────── متن پیام‌ها ─────────────────────────

	private static string BuildTemporaryNotice(Weighing w)
	{
		var last = w.Passes.MaxBy(p => p.Sequence)!;
		return $"ثبت موقت انجام شد — پلاک {w.PlateDisplay}، وزن {FormatKg(last.WeightKg)} کیلوگرم ({KindText(last.Kind)}). " +
			   $"خودرو در لیست انتظار است ({w.Passes.Count} وزن).";
	}

	private static string BuildFinalNotice(Weighing w)
	{
		var sb = new StringBuilder($"ثبت نهایی انجام شد — پلاک {w.PlateDisplay}");
		var segments = w.GetSegments();

		if (segments.Count == 0)
		{
			if (w.Passes.MaxBy(p => p.Sequence) is { } only)
				sb.Append($"{Environment.NewLine}فقط یک وزن ثبت شده است: {FormatKg(only.WeightKg)} کیلوگرم ({KindText(only.Kind)}).");
		}
		else
		{
			foreach (var s in segments)
			{
				sb.Append($"{Environment.NewLine}• {(string.IsNullOrWhiteSpace(s.CargoText) ? "بدون نوع بار" : s.CargoText)}")
				  .Append($" ({(s.IsLoading ? "بارگیری" : "تخلیه")}): {FormatKg(s.NetKg)} کیلوگرم");
			}

			if (segments.Count > 1)
				sb.Append($"{Environment.NewLine}جمع وزن بار: {FormatKg(w.TotalNetKg)} کیلوگرم");
		}

		return sb.ToString();
	}

	private static string KindText(WeightKind kind) => kind == WeightKind.Empty ? "خالی" : "پر";

	private static string FormatKg(decimal kg) => kg.ToString("#,##0.###", CultureInfo.InvariantCulture);

	// ───────────────────────── پاک‌کردن فرم ─────────────────────────

	/// <summary>فیلدهای فرم را برای خودروی بعدی خالی می‌کند (ایستگاه حفظ می‌شود؛ پیام نتیجه دست‌نخورده می‌ماند).</summary>
	private void ClearForm()
	{
		_detachedPlateKey = null;

		ReceiptNumber = string.Empty;
		Serial = string.Empty;
		PlateP1 = string.Empty;
		PlateP2 = string.Empty;
		PlateP3 = string.Empty;
		PlateP4 = string.Empty;
		DriverName = string.Empty;
		DriverPhone = string.Empty;
		SelectedVehicleType = null;
		SelectedCargoType = null;
		SelectedCompany = null;
		IsEmptyWeight = false;
		IsLoadedWeight = false;
		IsPaid = false;
		IsUnpaid = false;
		AmountText = string.Empty;
		IsManualWeight = false; // بازگشت به وزن باسکول برای توزین بعدی

		// فرم برای چندین خودرو باز می‌ماند؛ زمان ثبت باید برای هر خودرو تازه شود
		DateTimeText = PersianDateHelper.FormatDateTime(DateTime.Now);

		SetActive(null);
	}
}