using Didyar.Tozin.WindowsApp.Models.Enums;

namespace Didyar.Tozin.WindowsApp.Services.Interfaces;

public interface IWindowService
{
	/// <summary>پیام اطلاع‌رسانی با یک دکمه (موفقیت، خطا، هشدار، اطلاعات).</summary>
	void ShowMessage(string message, string title = "پیام", DialogKind kind = DialogKind.Info);

	/// <summary>پیام تأیید با دو دکمه. در صورت تأیید true برمی‌گرداند.</summary>
	bool Confirm(
		string message,
		string title = "تأیید",
		DialogKind kind = DialogKind.Question,
		string confirmText = "تأیید",
		string cancelText = "انصراف");

	/// <summary>پنجره‌ی متناظر با ViewModel را به‌صورت Dialog باز می‌کند.</summary>
	bool? ShowDialog<TViewModel>() where TViewModel : class;

	/// <summary>
	/// مثل نسخه‌ی بالا، ولی قبل از نمایش پنجره ViewModel را برای تنظیم اولیه به <paramref name="configure"/> می‌دهد.
	/// </summary>
	bool? ShowDialog<TViewModel>(Action<TViewModel> configure) where TViewModel : class;
}