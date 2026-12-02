using Didyar.Tozin.WindowsApp.Models.Weighings;

namespace Didyar.Tozin.WindowsApp.Services.Interfaces;

public interface IPrintService
{
	string TemplatePath { get; }
	string[] GetPrinters();

	/// <summary>چاپ مستقیم با تنظیمات ذخیره‌شده (چاپگر و تعداد نسخه).</summary>
	Task PrintAsync(Weighing weighing);

	/// <summary>خروجی PDF موقت و باز کردن آن (برای تست قالب).</summary>
	Task PreviewAsync(Weighing weighing);

	/// <summary>باز کردن Designer رایگان همراه برنامه با فایل قالب.</summary>
	void EditTemplate();

	/// <summary>قالب پیش‌فرض را دوباره می‌سازد (تغییرات کاربر از بین می‌رود).</summary>
	void ResetTemplate();
}