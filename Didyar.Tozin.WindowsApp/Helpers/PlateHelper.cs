namespace Didyar.Tozin.WindowsApp.Helpers;

/// <summary>پلاک ایرانی: P1 = دو رقم اول، P2 = حرف، P3 = سه رقم، P4 = کد شهر (دو رقم).</summary>
public static class PlateHelper
{
	public static bool IsComplete(string? p1, string? p2, string? p3, string? p4) =>
		p1?.Length == 2 && !string.IsNullOrEmpty(p2) && p3?.Length == 3 && p4?.Length == 2;

	/// <summary>کلید یکتا برای تطبیق پلاک‌ها (فقط وقتی پلاک کامل است معنی دارد).</summary>
	public static string ToKey(string p1, string p2, string p3, string p4) => $"{p1}-{p2}-{p3}-{p4}";

	public static string ToDisplay(string p1, string p2, string p3, string p4) => $"{p1} {p2} {p3} - {p4}";
}