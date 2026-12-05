using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Didyar.Tozin.WindowsApp.Models.Enums;
using Didyar.Tozin.WindowsApp.Services.Interfaces;
using System.IO;
using System.Windows.Media.Imaging;

namespace Didyar.Tozin.WindowsApp.ViewModels;

/// <summary>دیالوگ «گزارش توزین» برای یک رکورد؛ با <see cref="Configure"/> مقداردهی می‌شود.</summary>
public partial class WeighingDetailsViewModel : ObservableObject
{
	private readonly IWindowService _windows;
	private readonly IWeighingService _weighings;
	private readonly IPrintService _print;

	public WeighingDetailsViewModel(IWindowService windows, IWeighingService weighings, IPrintService print)
	{
		_windows = windows;
		_weighings = weighings;
		_print = print;
	}

	[ObservableProperty]
	[NotifyCanExecuteChangedFor(nameof(FinalizeCommand))]
	[NotifyCanExecuteChangedFor(nameof(CancelWeighingCommand))]
	private WeighingListItem? _item;

	[ObservableProperty]
	[NotifyCanExecuteChangedFor(nameof(FinalizeCommand))]
	[NotifyCanExecuteChangedFor(nameof(CancelWeighingCommand))]
	private bool _isBusy;

	/// <summary>
	/// بعد از نهایی‌کردن/لغو موفق (true) View پنجره را می‌بندد؛ نتیجه‌ی true به صفحه‌ی لیست می‌گوید دوباره بارگذاری کند.
	/// </summary>
	public event Action<bool>? CloseRequested;

	[ObservableProperty]
	[NotifyPropertyChangedFor(nameof(HasPassImage))]
	private BitmapSource? _passImage;

	public bool HasPassImage => PassImage is not null;

	[ObservableProperty] private string _imageCaption = string.Empty;

	private Guid? _shownPassId;

	public void Configure(WeighingListItem item)
	{
		Item = item;
		HideImage();   // تصویر فقط با کلیک کاربر نمایش داده می‌شود
	}

	[RelayCommand]
	private async Task ShowImageAsync(PassLine? line)
	{
		if (line is null || !line.HasImage)
			return;

		// کلیک دوباره روی همان وزن‌گیری، تصویر را می‌بندد
		if (_shownPassId == line.PassId && PassImage is not null)
		{
			HideImage();
			return;
		}

		try
		{
			var base64 = await _weighings.GetPassImageAsync(line.PassId);
			if (string.IsNullOrEmpty(base64))
			{
				HideImage();
				return;
			}

			PassImage = Decode(base64);
			_shownPassId = line.PassId;
			ImageCaption = $"تصویر دوربین — وزن‌گیری شماره {line.Sequence}  ({line.TimeText})";
		}
		catch (Exception ex)
		{
			_windows.ShowMessage($"نمایش تصویر ممکن نشد: {ex.Message}", "خطا", DialogKind.Error);
		}
	}

	[RelayCommand]
	private void HideImage()
	{
		PassImage = null;
		_shownPassId = null;
		ImageCaption = string.Empty;
	}

	private static BitmapImage Decode(string base64)
	{
		using var ms = new MemoryStream(Convert.FromBase64String(base64));
		var bmp = new BitmapImage();
		bmp.BeginInit();
		bmp.CacheOption = BitmapCacheOption.OnLoad;   // بعد از بسته‌شدن stream هم معتبر بماند
		bmp.StreamSource = ms;
		bmp.EndInit();
		bmp.Freeze();
		return bmp;
	}

	private bool CanAct() => !IsBusy && Item?.IsOpen == true;

	/// <summary>بستن توزین موقت بدون وزن جدید (مثلاً خودرو فقط یک‌بار وزن شده و دیگر برنمی‌گردد).</summary>
	[RelayCommand(CanExecute = nameof(CanAct))]
	private async Task FinalizeAsync()
	{
		if (Item is not { } item)
			return;

		var confirmed = _windows.Confirm(
			$"توزین موقت پلاک {item.PlateDisplay} بدون وزن جدید نهایی شود؟ بعد از این، خودرو از لیست انتظار خارج می‌شود.",
			"نهایی‌کردن توزین",
			DialogKind.Question,
			confirmText: "نهایی‌کردن");

		if (!confirmed)
			return;

		await RunAsync(() => _weighings.FinalizeAsync(item.Weighing.WeighingId));
	}

	/// <summary>لغو توزین موقت (مثلاً پلاک اشتباه ثبت شده یا خودرو منصرف شده).</summary>
	[RelayCommand(CanExecute = nameof(CanAct))]
	private async Task CancelWeighingAsync()
	{
		if (Item is not { } item)
			return;

		var confirmed = _windows.Confirm(
			$"توزین موقت پلاک {item.PlateDisplay} لغو شود؟ این کار قابل بازگشت نیست.",
			"لغو توزین",
			DialogKind.Warning,
			confirmText: "لغو توزین");

		if (!confirmed)
			return;

		await RunAsync(() => _weighings.CancelAsync(item.Weighing.WeighingId));
	}

	[RelayCommand(CanExecute = nameof(CanAct))]
	private void Edit()
	{
		if (Item is not { } item)
			return;

		var changed = _windows.ShowDialog<WeighingEditViewModel>(vm => vm.Configure(item.Weighing));

		// جزئیات قدیمی شده؛ با true بستن، لیست دوباره بارگذاری می‌شود
		if (changed == true)
			CloseRequested?.Invoke(true);
	}

	private async Task RunAsync(Func<Task> action)
	{
		IsBusy = true;
		try
		{
			await action();
			CloseRequested?.Invoke(true);
		}
		catch (Exception ex)
		{
			// مثلاً توزین در همین فاصله از جای دیگر بسته یا لغو شده است
			_windows.ShowMessage($"عملیات انجام نشد: {ex.Message}", "خطا", DialogKind.Error);
		}
		finally
		{
			IsBusy = false;
		}
	}

	/// <summary>فعلاً فقط جایگاه دکمه است؛ منطق چاپ بعداً همین‌جا اضافه می‌شود.</summary>
	[RelayCommand]
	private async Task Print()
	{
		if (Item is null)
			return;

		try
		{
			await _print.PrintAsync(Item.Weighing);
		}
		catch (Exception ex)
		{
			_windows.ShowMessage($"چاپ انجام نشد: {ex.Message}", "خطا", DialogKind.Error);
		}
	}
}