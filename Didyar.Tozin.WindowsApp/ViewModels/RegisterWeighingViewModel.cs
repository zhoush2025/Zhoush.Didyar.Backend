using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Didyar.Tozin.WindowsApp.Helpers;
using Didyar.Tozin.WindowsApp.Models.Common;
using Didyar.Tozin.WindowsApp.Models.Enums;
using Didyar.Tozin.WindowsApp.Models.Scale;
using Didyar.Tozin.WindowsApp.Models.Stations;
using Didyar.Tozin.WindowsApp.Models.VehicleTypes;
using Didyar.Tozin.WindowsApp.Models.Weighings;
using Didyar.Tozin.WindowsApp.Services.Implementations;
using Didyar.Tozin.WindowsApp.Services.Interfaces;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;
using System.Windows;

namespace Didyar.Tozin.WindowsApp.ViewModels;

public partial class RegisterWeighingViewModel : ObservableObject
{
	private readonly IStationService _stationService;
	private readonly IBasicDataService _basicDataService;
	private readonly IVehicleTypeService _vehicleTypeService;
	private readonly IScaleService _scale;
	private readonly IWindowService _windows;
	private readonly IPrintService _print;
	private bool _isClosed;

	public RegisterWeighingViewModel(
		IStationService stationService,
		IBasicDataService basicDataService,
		IVehicleTypeService vehicleTypeService,
		IScaleService scale,
		IWindowService windows,
		AuthSession session,
		IWeighingService weighings,
		ISyncService sync,
		IReceiptNumberService receipts,
		IPrintService print,
		IPlateRecognitionService plateAi)
	{
		_stationService = stationService;
		_basicDataService = basicDataService;
		_vehicleTypeService = vehicleTypeService;
		_scale = scale;
		_scale.WeightReceived += OnScaleWeightReceived;
		_scale.ConnectionChanged += OnScaleConnectionChanged;
		_windows = windows;
		_weighings = weighings;
		_receipts = receipts;
		_plateAi = plateAi;

		OperatorName = string.IsNullOrWhiteSpace(session.User?.FullName)
			? "کاربر"
			: session.User!.FullName;

		IsOffline = session.IsOffline;

		// زمان ثبت = لحظه‌ی باز شدن فرم؛ بعد از آن تغییر نمی‌کند
		DateTimeText = PersianDateHelper.FormatDateTime(DateTime.Now);
		_sync = sync;

		ApplyDefaultPayment();
		_print = print;
	}

	// ───────────────────────── داده‌های پایه ─────────────────────────

	public ObservableCollection<StationDto> Stations { get; } = new();
	public ObservableCollection<BasicDataItem> CargoTypes { get; } = new();
	public ObservableCollection<VehicleTypeDto> VehicleTypes { get; } = new();
	public ObservableCollection<BasicDataItem> Companies { get; } = new();

	/// <summary>اپراتور از روی کاربر واردشده تعیین می‌شود و قابل ویرایش نیست.</summary>
	public string OperatorName { get; }

	[ObservableProperty]
	private string _dateTimeText = string.Empty;

	[ObservableProperty]
	[NotifyCanExecuteChangedFor(nameof(SaveTemporaryCommand))]
	[NotifyCanExecuteChangedFor(nameof(SaveFinalCommand))]
	private bool _isLoading;

	[ObservableProperty]
	[NotifyPropertyChangedFor(nameof(HasLoadError))]
	private string? _loadError;

	public bool HasLoadError => !string.IsNullOrWhiteSpace(LoadError);

	// ───────────────────────── فیلدهای فرم ─────────────────────────

	[ObservableProperty]
	[NotifyPropertyChangedFor(nameof(SerialPortInfo))]
	[NotifyPropertyChangedFor(nameof(CameraTitle))]
	[NotifyPropertyChangedFor(nameof(CameraStatusText))]
	[NotifyPropertyChangedFor(nameof(CameraUrl))]
	[NotifyCanExecuteChangedFor(nameof(SaveTemporaryCommand))]
	[NotifyCanExecuteChangedFor(nameof(SaveFinalCommand))]
	[NotifyCanExecuteChangedFor(nameof(RefreshPlateCommand))]
	private StationDto? _selectedStation;

	[ObservableProperty] private string _receiptNumber = string.Empty;
	[ObservableProperty] private string _serial = string.Empty;
	// پلاک ایرانی: P1 = دو رقم اول، P2 = حرف وسط، P3 = سه رقم، P4 = کد شهر (دو رقم آخر)
	[ObservableProperty] private string _plateP1 = string.Empty;
	[ObservableProperty] private string _plateP2 = string.Empty;
	[ObservableProperty] private string _plateP3 = string.Empty;
	[ObservableProperty] private string _plateP4 = string.Empty;
	[ObservableProperty] private string _driverName = string.Empty;
	[ObservableProperty] private VehicleTypeDto? _selectedVehicleType;

	/// <summary>با انتخاب نوع وسیله، مبلغ توزین آن به‌صورت خودکار در فیلد مبلغ قرار می‌گیرد (قابل ویرایش است).</summary>
	partial void OnSelectedVehicleTypeChanged(VehicleTypeDto? value)
	{
		if (value is not null)
			AmountText = value.TozinPrice.ToString(CultureInfo.InvariantCulture);
	}
	[ObservableProperty] private BasicDataItem? _selectedCargoType;
	[ObservableProperty] private BasicDataItem? _selectedCompany;

	// وزن خالی / وزن پر (دو RadioButton هم‌گروه؛ تا کاربر انتخاب نکند هر دو false هستند)
	[ObservableProperty] private bool _isEmptyWeight;
	[ObservableProperty] private bool _isLoadedWeight;

	// پرداخت شده / پرداخت نشده	
	[ObservableProperty] private bool _isPaid;
	[ObservableProperty] private bool _isUnpaid;

	/// <summary>مبلغ به تومان؛ فقط رقم نگه داشته می‌شود (ارقام فارسی هم تبدیل می‌شوند).</summary>
	[ObservableProperty] private string _amountText = string.Empty;

	/// <summary>نشانگر «حالت آفلاین» در نوار عنوان.</summary>
	public bool IsOffline { get; }

	public string AmountDisplay =>
		long.TryParse(AmountText, NumberStyles.None, CultureInfo.InvariantCulture, out var v) && v > 0
			? $"{v.ToString("N0", CultureInfo.InvariantCulture)} تومان"
			: string.Empty;

	partial void OnAmountTextChanged(string value)
	{
		var normalized = DigitHelper.NormalizeDigits(value);
		if (normalized != value)
		{
			AmountText = normalized; // دوباره همین متد با مقدار تمیز صدا زده می‌شود
			return;
		}

		OnPropertyChanged(nameof(AmountDisplay));
	}

	// ───────────────────────── دوربین ─────────────────────────

	public string CameraTitle => SelectedStation?.Name ?? "دوربین ایستگاه";

	/// <summary>آدرس RTSP ایستگاه انتخاب‌شده؛ با تغییر ایستگاه، پخش به‌صورت خودکار عوض می‌شود.</summary>
	public string? CameraUrl => SelectedStation?.CameraRtsp;

	/// <summary>true وقتی تصویر زنده از دوربین دریافت می‌شود (از کنترل پخش می‌آید).</summary>
	[ObservableProperty] private bool _isCameraLive;

	public bool HasCamera => !string.IsNullOrWhiteSpace(SelectedStation?.CameraRtsp);

	/// <summary>متن حالت بی‌استفاده‌ی پخش (وقتی ایستگاه یا دوربین مشخص نیست).</summary>
	public string CameraStatusText =>
		SelectedStation is null ? "ابتدا ایستگاه را انتخاب کنید"
		: "برای این ایستگاه دوربینی تعریف نشده است";

	/// <summary>View تنظیمش می‌کند؛ تصویر JPEG/Base64 فریم زنده‌ی دوربین یا null.</summary>
	public Func<string?>? CaptureSnapshot { get; set; }

	[ObservableProperty] private string _driverPhone = string.Empty;

	partial void OnDriverPhoneChanged(string value)
	{
		var normalized = DigitHelper.NormalizeDigits(value); // ارقام فارسی/عربی ← انگلیسی، بقیه حذف
		if (normalized != value)
			DriverPhone = normalized;
	}

	// ───────────────────────── باسکول (سریال پورت) ─────────────────────────

	[ObservableProperty] private string _weightText = "---";

	/// <summary>
	/// وزن معتبر فعلی برای ثبت توزین: در حالت عادی آخرین وزن باسکول، در حالت دستی عددی که کاربر نوشته.
	/// null یعنی هنوز وزنی نیامده / ارتباط قطع است / عدد دستی نامعتبر است.
	/// </summary>
	[ObservableProperty] private decimal? _currentWeight;

	/// <summary>پیام وضعیت/خطای باسکول (مثلاً پورت پیدا نشد).</summary>
	[ObservableProperty] private string? _scaleMessage;

	/// <summary>آخرین داده‌ی خام دریافتی از پورت؛ برای عیب‌یابی فرمت باسکول.</summary>
	[ObservableProperty] private string _lastRawData = string.Empty;

	[ObservableProperty]
	[NotifyPropertyChangedFor(nameof(ScaleStatusText))]
	private bool _isScaleConnected;

	public string ScaleStatusText => IsScaleConnected ? "متصل" : "عدم اتصال";

	public string SerialPortInfo =>
		SelectedStation is null || string.IsNullOrWhiteSpace(SelectedStation.Com)
			? "پورت سریال تعریف نشده"
			: $"{SelectedStation.Com}  •  {SelectedStation.BaudRate} bps  •  {SelectedStation.DataBits} bit";

	// ───────────────────────── وزن دستی ─────────────────────────

	/// <summary>آخرین وزن دریافتی از باسکول؛ حتی در حالت دستی نگه داشته می‌شود تا با برگشت به حالت باسکول نمایش داده شود.</summary>
	private decimal? _lastScaleWeight;

	/// <summary>true یعنی اپراتور وزن را دستی وارد می‌کند و وزن باسکول روی فرم اثری ندارد.</summary>
	[ObservableProperty] private bool _isManualWeight;

	/// <summary>true فقط وقتی کادر تایپ وزن باز است؛ با Enter بسته می‌شود ولی وزن دستی (IsManualWeight) فعال می‌ماند.</summary>
	[ObservableProperty] private bool _isEditingManualWeight;

	/// <summary>متن وزن واردشده‌ی دستی؛ فقط رقم و یک نقطه‌ی اعشار.</summary>
	[ObservableProperty] private string _manualWeightText = string.Empty;

	/// <summary>
	/// حالت باسکول ← شروع تایپ دستی؛ در حالت دستی (چه در حال تایپ، چه بعد از Enter) ← بازگشت به وزن باسکول.
	/// </summary>
	[RelayCommand]
	private void ToggleManualWeight()
	{
		if (IsManualWeight)
		{
			IsManualWeight = false;
			return;
		}

		IsManualWeight = true;
		IsEditingManualWeight = true;
	}

	/// <summary>
	/// Enter در کادر وزن دستی: وزن همان‌طور که از باسکول نمایش داده می‌شود نشان داده می‌شود و کادر تایپ بسته می‌شود.
	/// وزن دستی تا زمان بازگشت به باسکول (یا پاک‌کردن فرم) ثابت می‌ماند. اگر کادر خالی/نامعتبر باشد به باسکول برمی‌گردد.
	/// </summary>
	[RelayCommand]
	private void CommitManualWeight()
	{
		if (!IsEditingManualWeight)
			return;

		if (CurrentWeight is { } w)
		{
			WeightText = w.ToString("#,##0.###", CultureInfo.InvariantCulture);
			IsEditingManualWeight = false;
		}
		else
		{
			IsManualWeight = false;
		}
	}

	partial void OnIsManualWeightChanged(bool value)
	{
		ManualWeightText = string.Empty;

		if (value)
		{
			CurrentWeight = null;
		}
		else
		{
			IsEditingManualWeight = false;
			ApplyScaleWeight(_lastScaleWeight);
		}
	}

	partial void OnManualWeightTextChanged(string value)
	{
		var normalized = NormalizeWeightInput(value);
		if (normalized != value)
		{
			ManualWeightText = normalized; // دوباره همین متد با مقدار تمیز صدا زده می‌شود
			return;
		}

		if (!IsEditingManualWeight)
			return;

		CurrentWeight = decimal.TryParse(
			normalized, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var w) ? w : null;
	}

	/// <summary>ارقام فارسی/عربی را انگلیسی می‌کند، فقط یک نقطه‌ی اعشار نگه می‌دارد و باقی کاراکترها را حذف می‌کند.</summary>
	private static string NormalizeWeightInput(string? input)
	{
		if (string.IsNullOrEmpty(input))
			return string.Empty;

		var sb = new StringBuilder(input.Length);
		var hasDot = false;

		foreach (var c in input)
		{
			if (c is >= '0' and <= '9')
				sb.Append(c);
			else if (c is >= '\u06F0' and <= '\u06F9')
				sb.Append((char)('0' + (c - '\u06F0')));
			else if (c is >= '\u0660' and <= '\u0669')
				sb.Append((char)('0' + (c - '\u0660')));
			else if (c is '.' or '\u066B' or '/' or ',')
			{
				if (!hasDot)
				{
					sb.Append('.');
					hasDot = true;
				}
			}
		}

		return sb.ToString();
	}

	private void ApplyScaleWeight(decimal? weight)
	{
		CurrentWeight = weight;
		WeightText = weight is { } w ? w.ToString("#,##0.###", CultureInfo.InvariantCulture) : "---";
	}

	partial void OnSelectedStationChanged(StationDto? value) => ConfigureScale(value);

	private void ConfigureScale(StationDto? station)
	{
		ScaleLog.Write($"ConfigureScale: station = {station?.Name ?? "null"}, com = {station?.Com ?? "null"}");
		_scale.Stop();
		ResetScaleWeight();
		IsScaleConnected = false;
		LastRawData = string.Empty;

		if (station is null)
		{
			ScaleMessage = null;
			return;
		}

		if (string.IsNullOrWhiteSpace(station.Com))
		{
			ScaleMessage = "برای این ایستگاه پورت سریال تعریف نشده است.";
			return;
		}

		ScaleMessage = "در حال اتصال به باسکول…";

		try
		{
			_scale.Start(new SerialPortConfig(station.Com.Trim(), station.BaudRate, station.DataBits));
		}
		catch (Exception ex)
		{
			ScaleLog.Write($"Start failed: {ex}");
			ScaleMessage = $"شروع ارتباط با باسکول ناموفق بود: {ex.Message}";
		}
	}

	/// <summary>وزن باسکول را پاک می‌کند؛ در حالت دستی وزن واردشده‌ی کاربر دست‌نخورده می‌ماند.</summary>
	private void ResetScaleWeight()
	{
		_lastScaleWeight = null;

		if (IsManualWeight)
			return;

		CurrentWeight = null;
		WeightText = "---";
	}

	// رویدادهای باسکول روی ترد پس‌زمینه می‌آیند؛ به ترد UI منتقل می‌شوند
	private void OnScaleConnectionChanged(bool connected, string? message)
		=> RunOnUi(() =>
		{
			IsScaleConnected = connected;

			if (connected)
			{
				ScaleMessage = message ?? (_lastScaleWeight is null ? "در انتظار دریافت وزن از باسکول…" : null);
			}
			else
			{
				ResetScaleWeight();
				ScaleMessage = message ?? "ارتباط با باسکول برقرار نیست.";
			}
		});

	private void OnScaleWeightReceived(ScaleReading reading)
		=> RunOnUi(() =>
		{
			LastRawData = reading.Raw;

			if (reading.Weight is { } weight)
			{
				_lastScaleWeight = weight;

				// در حالت دستی، وزن باسکول فقط نگه داشته می‌شود و روی فرم اثری ندارد
				if (IsManualWeight)
					return;

				ApplyScaleWeight(weight);
				ScaleMessage = null;
			}
			else if (!IsManualWeight && CurrentWeight is null)
			{
				ScaleMessage = "داده دریافت شد ولی وزن از آن تشخیص داده نشد؛ داده‌ی خام را بررسی کنید.";
			}
		});

	private void RunOnUi(Action action)
		=> Application.Current?.Dispatcher.BeginInvoke(() =>
		{
			if (!_isClosed)
				action();
		});

	/// <summary>هنگام بسته‌شدن پنجره صدا زده می‌شود: ارتباط با باسکول قطع و منابع آزاد می‌شوند.</summary>
	public void Shutdown()
	{
		_isClosed = true;
		StopPlateAi();
		_liveTimer.Stop();
		_scale.WeightReceived -= OnScaleWeightReceived;
		_scale.ConnectionChanged -= OnScaleConnectionChanged;
		_scale.Dispose();
	}

	// ───────────────────────── دستورها ─────────────────────────

	/// <summary>دریافت لیست ایستگاه‌ها و نوع بار از سرور (هنگام باز شدن پنجره و دکمه‌ی «تلاش مجدد»).</summary>
	[RelayCommand]
	public async Task LoadDataAsync()
	{
		IsLoading = true;
		LoadError = null;

		try
		{
			await RefreshOpenWeighingsAsync();

			var stationsTask = _stationService.GetStationsAsync(pageSize: 100);
			var cargoTask = _basicDataService.GetItemsAsync(BasicDataTypes.CargoType);
			var companyTask = _basicDataService.GetItemsAsync(BasicDataTypes.TozinCompany);
			var vehicleTask = _vehicleTypeService.GetVehicleTypesAsync(pageSize: 100);

			await Task.WhenAll(stationsTask, cargoTask, companyTask, vehicleTask);

			var errors = new List<string>();

			var stationsResult = stationsTask.Result;
			if (stationsResult.IsSuccess && stationsResult.Data is not null)
				Replace(Stations, stationsResult.Data.Data);
			else
				errors.Add("دریافت ایستگاه‌ها: " + stationsResult.GetErrorText());

			var cargoResult = cargoTask.Result;
			if (cargoResult.IsSuccess && cargoResult.Data is not null)
				Replace(CargoTypes, cargoResult.Data);
			else
				errors.Add("دریافت نوع بار: " + cargoResult.GetErrorText());

			var companyResult = companyTask.Result;
			if (companyResult.IsSuccess && companyResult.Data is not null)
				Replace(Companies, companyResult.Data);
			else
				errors.Add("دریافت شرکت‌ها: " + companyResult.GetErrorText());

			var vehicleResult = vehicleTask.Result;
			if (vehicleResult.IsSuccess && vehicleResult.Data is not null)
				Replace(VehicleTypes, vehicleResult.Data.Data);
			else
				errors.Add("دریافت نوع وسیله: " + vehicleResult.GetErrorText());

			LoadError = errors.Count > 0 ? string.Join(Environment.NewLine, errors) : null;

			if (SelectedStation is null && Stations.Count == 1)
				SelectedStation = Stations[0];

			await _receipts.TopUpAsync();
			await RefreshReceiptPreviewAsync();

			StartLiveSync();
			StartPlateAi();
		}
		finally
		{
			IsLoading = false;
		}
	}

	/// <summary>کلید F7: وزن پر.</summary>
	[RelayCommand]
	private void SelectLoadedWeight()
	{
		IsEmptyWeight = false;
		IsLoadedWeight = true;
	}

	/// <summary>کلید F8: وزن خالی.</summary>
	[RelayCommand]
	private void SelectEmptyWeight()
	{
		IsLoadedWeight = false;
		IsEmptyWeight = true;
	}

	/// <summary>پاک‌کردن فرم برای توزین بعدی؛ ایستگاه انتخاب‌شده حفظ می‌شود و وزن به حالت باسکول برمی‌گردد.</summary>
	[RelayCommand]
	private void Clear()
	{
		ClearForm();
		Notice = null;
	}

	/// <summary>دیالوگ افزودن نوع بار؛ بعد از ثبت، آیتم جدید به لیست اضافه و خودکار انتخاب می‌شود.</summary>
	[RelayCommand]
	private void AddCargoType()
	{
		AddItemDialogViewModel? dialog = null;

		var ok = _windows.ShowDialog<AddItemDialogViewModel>(vm =>
		{
			dialog = vm;
			vm.Configure(
				dialogTitle: "افزودن نوع بار",
				nameLabel: "عنوان نوع بار",
				namePlaceholder: "مثلاً: مصالح ساختمانی",
				showPrice: false,
				submit: (name, _) => _basicDataService.CreateAsync(BasicDataTypes.CargoType, name));
		});

		if (ok != true || dialog is null || dialog.CreatedId == Guid.Empty)
			return;

		var item = new BasicDataItem { Id = dialog.CreatedId, Text = dialog.Name.Trim() };
		CargoTypes.Add(item);
		SelectedCargoType = item;
	}

	/// <summary>دیالوگ افزودن نوع وسیله؛ بعد از ثبت، انتخاب می‌شود و مبلغش در فیلد مبلغ می‌نشیند.</summary>
	[RelayCommand]
	private void AddVehicleType()
	{
		AddItemDialogViewModel? dialog = null;

		var ok = _windows.ShowDialog<AddItemDialogViewModel>(vm =>
		{
			dialog = vm;
			vm.Configure(
				dialogTitle: "افزودن نوع وسیله نقلیه",
				nameLabel: "عنوان نوع وسیله",
				namePlaceholder: "مثلاً: تریلی",
				showPrice: true,
				submit: (title, price) => _vehicleTypeService.CreateAsync(title, price));
		});

		if (ok != true || dialog is null || dialog.CreatedId == Guid.Empty)
			return;

		var priceValue = dialog.PriceValue;
		var item = new VehicleTypeDto
		{
			VehicleTypeId = dialog.CreatedId,
			Title = dialog.Name.Trim(),
			TozinPrice = priceValue,
			TozinPriceText = $"{priceValue.ToString("N0", CultureInfo.InvariantCulture)} تومان"
		};
		VehicleTypes.Add(item);
		SelectedVehicleType = item;
	}

	// ───────────────────────── ابزارها ─────────────────────────

	private static void Replace<T>(ObservableCollection<T> target, IEnumerable<T> items)
	{
		target.Clear();
		foreach (var item in items)
			target.Add(item);
	}
}