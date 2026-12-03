using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Didyar.Tozin.WindowsApp.Helpers;
using Didyar.Tozin.WindowsApp.Models.Common;
using Didyar.Tozin.WindowsApp.Models.VehicleTypes;
using Didyar.Tozin.WindowsApp.Models.Weighings;
using Didyar.Tozin.WindowsApp.Services.Interfaces;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;

namespace Didyar.Tozin.WindowsApp.ViewModels;

/// <summary>یک وزن‌گیری قابل ویرایش داخل دیالوگ.</summary>
public partial class EditablePassItem : ObservableObject
{
	private readonly WeighingPass _source;

	public EditablePassItem(WeighingPass source)
	{
		_source = source;
		_isLoaded = source.Kind == WeightKind.Loaded;
		_weightText = source.WeightKg.ToString("0.###", CultureInfo.InvariantCulture);
	}

	public Guid PassId => _source.PassId;
	public int Sequence => _source.Sequence;
	public string StationName => _source.StationName;

	[ObservableProperty]
	[NotifyPropertyChangedFor(nameof(IsEmpty))]
	private bool _isLoaded;

	public bool IsEmpty
	{
		get => !IsLoaded;
		set { if (value) IsLoaded = false; }
	}

	[ObservableProperty] private string _weightText;
	[ObservableProperty] private BasicDataItem? _selectedCargo;

	public decimal? Weight =>
		decimal.TryParse(WeightText, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var w) ? w : null;

	partial void OnWeightTextChanged(string value)
	{
		var normalized = Normalize(value);
		if (normalized != value)
			WeightText = normalized;
	}

	/// <summary>بعد از آمدن لیست نوع بار، انتخاب فعلی را با لیست تطبیق می‌دهد.</summary>
	public void ResolveCargo(ObservableCollection<BasicDataItem> cargos)
	{
		if (_source.CargoTypeId is not { } id)
			return;

		var found = cargos.FirstOrDefault(c => c.Id == id);
		if (found is null && !string.IsNullOrWhiteSpace(_source.CargoTypeText))
		{
			found = new BasicDataItem { Id = id, Text = _source.CargoTypeText! };
			cargos.Add(found);
		}

		SelectedCargo = found;
	}

	public WeighingPass ToPass()
	{
		var weight = Weight ?? _source.WeightKg;
		var changed = weight != _source.WeightKg;

		return new WeighingPass
		{
			PassId = _source.PassId,
			Sequence = _source.Sequence,
			Kind = IsLoaded ? WeightKind.Loaded : WeightKind.Empty,
			WeightKg = weight,
			CargoTypeId = SelectedCargo?.Id,
			CargoTypeText = SelectedCargo?.Text,
			// وزن عوض شده یعنی دیگر از باسکول نیست
			IsManual = _source.IsManual || changed,
			RawData = changed ? null : _source.RawData
		};
	}

	private static string Normalize(string? input)
	{
		if (string.IsNullOrEmpty(input))
			return string.Empty;

		var sb = new StringBuilder(input.Length);
		var hasDot = false;
		foreach (var c in input)
		{
			if (c is >= '0' and <= '9') sb.Append(c);
			else if (c is >= '\u06F0' and <= '\u06F9') sb.Append((char)('0' + (c - '\u06F0')));
			else if (c is >= '\u0660' and <= '\u0669') sb.Append((char)('0' + (c - '\u0660')));
			else if (c is '.' or '\u066B' or '/' or ',')
			{
				if (!hasDot) { sb.Append('.'); hasDot = true; }
			}
		}
		return sb.ToString();
	}
}

/// <summary>دیالوگ ویرایش توزین موقت؛ با <see cref="Configure"/> مقداردهی می‌شود.</summary>
public partial class WeighingEditViewModel : ObservableObject
{
	private readonly IWeighingService _weighings;
	private readonly IBasicDataService _basicData;
	private readonly IVehicleTypeService _vehicleTypes;

	private Weighing? _weighing;
	private Guid? _originalVehicleTypeId;

	public WeighingEditViewModel(
		IWeighingService weighings, IBasicDataService basicData, IVehicleTypeService vehicleTypes)
	{
		_weighings = weighings;
		_basicData = basicData;
		_vehicleTypes = vehicleTypes;
	}

	public ObservableCollection<BasicDataItem> CargoTypes { get; } = new();
	public ObservableCollection<VehicleTypeDto> VehicleTypes { get; } = new();
	public ObservableCollection<EditablePassItem> Passes { get; } = new();

	[ObservableProperty] private string _plateP1 = string.Empty;
	[ObservableProperty] private string _plateP2 = string.Empty;
	[ObservableProperty] private string _plateP3 = string.Empty;
	[ObservableProperty] private string _plateP4 = string.Empty;
	[ObservableProperty] private string _driverName = string.Empty;
	[ObservableProperty] private string _companyName = string.Empty;
	[ObservableProperty] private string _receiptNumber = string.Empty;
	[ObservableProperty] private string _serial = string.Empty;
	[ObservableProperty] private string _amountText = string.Empty;
	[ObservableProperty] private bool _isPaid;
	[ObservableProperty] private bool _isUnpaid;
	[ObservableProperty] private VehicleTypeDto? _selectedVehicleType;

	[ObservableProperty][NotifyPropertyChangedFor(nameof(HasError))] private string? _errorMessage;
	public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);

	[ObservableProperty]
	[NotifyCanExecuteChangedFor(nameof(SaveCommand))]
	private bool _isBusy;

	[ObservableProperty]
	[NotifyCanExecuteChangedFor(nameof(SaveCommand))]
	private bool _isLoadingLists;

	/// <summary>نتیجه‌ی ذخیره؛ true یعنی صدا زننده باید لیست را تازه کند.</summary>
	public event Action<bool>? CloseRequested;

	partial void OnAmountTextChanged(string value)
	{
		var normalized = DigitHelper.NormalizeDigits(value);
		if (normalized != value)
			AmountText = normalized;
	}

	public string AmountDisplay =>
		long.TryParse(AmountText, NumberStyles.None, CultureInfo.InvariantCulture, out var v) && v > 0
			? $"{v.ToString("N0", CultureInfo.InvariantCulture)} تومان"
			: string.Empty;

	public string Title => _weighing is null ? "ویرایش توزین" : $"ویرایش توزین موقت — {_weighing.PlateDisplay}";

	public void Configure(Weighing w)
	{
		_weighing = w;
		_originalVehicleTypeId = w.VehicleTypeId;

		PlateP1 = w.PlateP1;
		PlateP2 = w.PlateP2;
		PlateP3 = w.PlateP3;
		PlateP4 = w.PlateP4;
		DriverName = w.DriverName;
		DriverPhone = w.DriverPhone;	
		CompanyName = w.CompanyName;
		ReceiptNumber = w.ReceiptNumber;
		Serial = w.Serial;
		AmountText = w.AmountToman > 0 ? w.AmountToman.ToString(CultureInfo.InvariantCulture) : string.Empty;
		IsPaid = w.Payment == PaymentState.Paid;
		IsUnpaid = w.Payment == PaymentState.Unpaid;

		Passes.Clear();
		foreach (var p in w.Passes.OrderBy(p => p.Sequence))
			Passes.Add(new EditablePassItem(p));

		OnPropertyChanged(nameof(Title));
		OnPropertyChanged(nameof(AmountDisplay));

		_ = LoadListsAsync();
	}

	private async Task LoadListsAsync()
	{
		IsLoadingLists = true;
		try
		{
			var cargoTask = _basicData.GetItemsAsync(BasicDataTypes.CargoType);
			var vehicleTask = _vehicleTypes.GetVehicleTypesAsync(pageSize: 1000);
			await Task.WhenAll(cargoTask, vehicleTask);

			if (cargoTask.Result is { IsSuccess: true, Data: { } cargos })
			{
				CargoTypes.Clear();
				foreach (var c in cargos) CargoTypes.Add(c);
			}

			if (vehicleTask.Result is { IsSuccess: true, Data: { } vehicles })
			{
				VehicleTypes.Clear();
				foreach (var v in vehicles.Data) VehicleTypes.Add(v);
			}

			foreach (var pass in Passes)
				pass.ResolveCargo(CargoTypes);

			if (_originalVehicleTypeId is { } vid)
				SelectedVehicleType = VehicleTypes.FirstOrDefault(v => v.VehicleTypeId == vid);
		}
		catch (Exception ex)
		{
			ErrorMessage = $"دریافت لیست‌ها ناموفق بود: {ex.Message}";
		}
		finally
		{
			IsLoadingLists = false;
		}
	}

	private bool CanSave() => !IsBusy && !IsLoadingLists && _weighing is not null;

	private string? Validate()
	{
		if (!PlateHelper.IsComplete(PlateP1, PlateP2, PlateP3, PlateP4))
			return "پلاک خودرو را کامل وارد کنید.";

		foreach (var p in Passes)
		{
			if (p.Weight is null or <= 0m)
				return $"وزن معتبر برای وزن‌گیری شماره {p.Sequence} وارد کنید.";
			if (p.IsLoaded && p.SelectedCargo is null)
				return $"برای وزن‌گیری شماره {p.Sequence} (وزن پر) نوع بار را انتخاب کنید.";
		}

		return null;
	}

	[ObservableProperty] private string _driverPhone = string.Empty;

	partial void OnDriverPhoneChanged(string value)
	{
		var normalized = DigitHelper.NormalizeDigits(value);
		if (normalized != value)
			DriverPhone = normalized;
	}

	[RelayCommand(CanExecute = nameof(CanSave))]
	private async Task SaveAsync()
	{
		ErrorMessage = Validate();
		if (ErrorMessage is not null || _weighing is null)
			return;

		var header = new Weighing
		{
			WeighingId = _weighing.WeighingId,
			PlateKey = PlateHelper.ToKey(PlateP1, PlateP2, PlateP3, PlateP4),
			PlateP1 = PlateP1,
			PlateP2 = PlateP2,
			PlateP3 = PlateP3,
			PlateP4 = PlateP4,
			DriverName = DriverName.Trim(),
			DriverPhone = DriverPhone.Trim(),
			CompanyName = CompanyName.Trim(),
			VehicleTypeId = SelectedVehicleType?.VehicleTypeId,
			VehicleTypeTitle = SelectedVehicleType?.Title,
			ReceiptNumber = ReceiptNumber.Trim(),
			Serial = Serial.Trim(),
			AmountToman = long.TryParse(AmountText, NumberStyles.None, CultureInfo.InvariantCulture, out var amount) ? amount : 0,
			Payment = IsPaid ? PaymentState.Paid : IsUnpaid ? PaymentState.Unpaid : PaymentState.Unknown
		};

		IsBusy = true;
		try
		{
			await _weighings.UpdateOpenAsync(header, Passes.Select(p => p.ToPass()).ToList());
			CloseRequested?.Invoke(true);
		}
		catch (Exception ex)
		{
			ErrorMessage = ex.Message;
		}
		finally
		{
			IsBusy = false;
		}
	}
}