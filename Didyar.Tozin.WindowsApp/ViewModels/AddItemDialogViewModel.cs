using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Didyar.Tozin.WindowsApp.Helpers;
using Didyar.Tozin.WindowsApp.Models.Api;
using System.Globalization;
using System.Xml.Linq;
using System.Xml;

namespace Didyar.Tozin.WindowsApp.ViewModels;

/// <summary>
/// دیالوگ جمع‌وجور «افزودن سریع» (عنوان + اختیاراً مبلغ). با <see cref="Configure"/> برای هر مورد تنظیم می‌شود.
/// </summary>
public partial class AddItemDialogViewModel : ObservableObject
{
	private Func<string, long, Task<ApiResponse<Guid>>>? _submit;

	[ObservableProperty] private string _dialogTitle = string.Empty;
	[ObservableProperty] private string _nameLabel = string.Empty;
	[ObservableProperty] private string _namePlaceholder = string.Empty;

	[ObservableProperty]
	[NotifyCanExecuteChangedFor(nameof(SaveCommand))]
	private bool _showPrice;

	[ObservableProperty]
	[NotifyCanExecuteChangedFor(nameof(SaveCommand))]
	private string _name = string.Empty;

	[ObservableProperty]
	[NotifyCanExecuteChangedFor(nameof(SaveCommand))]
	private string _priceText = string.Empty;

	[ObservableProperty]
	[NotifyCanExecuteChangedFor(nameof(SaveCommand))]
	private bool _isBusy;

	[ObservableProperty]
	private string? _errorMessage;

	/// <summary>شناسه‌ی آیتم ثبت‌شده؛ بعد از موفقیت مقدار می‌گیرد.</summary>
	public Guid CreatedId { get; private set; }

	/// <summary>بعد از ثبت موفق (true) یا انصراف (false) View این رویداد را می‌گیرد و پنجره را می‌بندد.</summary>
	public event Action<bool>? CloseRequested;

	public long PriceValue =>
		long.TryParse(PriceText, NumberStyles.None, CultureInfo.InvariantCulture, out var v) ? v : 0;

	public string PriceDisplay =>
		PriceValue > 0 ? $"{PriceValue.ToString("N0", CultureInfo.InvariantCulture)} تومان" : string.Empty;

	partial void OnPriceTextChanged(string value)
	{
		var normalized = DigitHelper.NormalizeDigits(value);
		if (normalized != value)
		{
			PriceText = normalized;
			return;
		}

		OnPropertyChanged(nameof(PriceValue));
		OnPropertyChanged(nameof(PriceDisplay));
	}

	public void Configure(
		string dialogTitle,
		string nameLabel,
		string namePlaceholder,
		bool showPrice,
		Func<string, long, Task<ApiResponse<Guid>>> submit)
	{
		DialogTitle = dialogTitle;
		NameLabel = nameLabel;
		NamePlaceholder = namePlaceholder;
		ShowPrice = showPrice;
		_submit = submit;
		SaveCommand.NotifyCanExecuteChanged();
	}

	private bool CanSave() =>
	!IsBusy &&
		_submit is not null &&
		!string.IsNullOrWhiteSpace(Name) &&
		(!ShowPrice || PriceValue > 0);

	[RelayCommand(CanExecute = nameof(CanSave))]
	private async Task SaveAsync()
	{
		IsBusy = true;
		ErrorMessage = null;

		try
		{
			var result = await _submit!(Name.Trim(), PriceValue);

			if (result.IsSuccess && result.Data != Guid.Empty)
			{
				CreatedId = result.Data;
				CloseRequested?.Invoke(true);
			}
			else
			{
				ErrorMessage = result.GetErrorText();
			}
		}
		finally
		{
			IsBusy = false;
		}
	}
}