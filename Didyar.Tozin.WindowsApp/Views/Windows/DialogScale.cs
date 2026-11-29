using System;
using System.Windows;
using System.Windows.Media;

namespace Didyar.Tozin.WindowsApp.Views.Windows;

/// <summary>
/// مقیاس‌دهی پنجره‌های کوچک (دیالوگ‌ها) بر اساس رزولوشن مانیتور.
/// برای هر دیالوگ جدید فقط کافی است بعد از InitializeComponent این را صدا بزنید:
/// DialogScale.Apply(this, RootScale);
/// </summary>
internal static class DialogScale
{
	// پایه: مانیتور 1920×1080 (فضای قابل‌استفاده حدود 1920×1040) = مقیاس 1.0
	private const double BaseWidth = 1920;
	private const double BaseHeight = 1040;

	private const double MinScale = 0.75;   // لپ‌تاپ‌های کوچک (مثلاً 1366×768)
	private const double MaxScale = 1.15;   // مانیتورهای بزرگ (2K / 4K)

	public static double GetScale()
	{
		Rect area = SystemParameters.WorkArea;   // DIP؛ اسکیل ویندوز خودکار لحاظ می‌شود
		double scale = Math.Min(area.Width / BaseWidth, area.Height / BaseHeight);
		return Math.Max(MinScale, Math.Min(MaxScale, scale));
	}

	/// <summary>محتوا را مقیاس می‌دهد و عرض پنجره (که در XAML به‌عنوان عرض طراحی آمده) را هم‌اندازه می‌کند.</summary>
	public static void Apply(Window window, ScaleTransform transform)
	{
		double scale = GetScale();

		transform.ScaleX = scale;
		transform.ScaleY = scale;

		if (!double.IsNaN(window.Width))
			window.Width *= scale;
	}
}
