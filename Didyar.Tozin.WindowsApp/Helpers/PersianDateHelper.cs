using System.Globalization;

namespace Didyar.Tozin.WindowsApp.Helpers;

public static class PersianDateHelper
{
	private static readonly PersianCalendar Calendar = new();

	// DayOfWeek: Sunday = 0
	private static readonly string[] DayNames =
	{
		"یکشنبه", "دوشنبه", "سه‌شنبه", "چهارشنبه",
		"پنجشنبه", "جمعه", "شنبه"
	};

	/// <summary>مثال: شنبه، 1405/09/06</summary>
	public static string FormatDateWithDay(DateTime d) =>
		$"{DayNames[(int)d.DayOfWeek]}، {FormatDate(d)}";

	/// <summary>مثال: 1405/09/06</summary>
	public static string FormatDate(DateTime d) =>
		$"{Calendar.GetYear(d):0000}/{Calendar.GetMonth(d):00}/{Calendar.GetDayOfMonth(d):00}";

	/// <summary>مثال: 1405/09/06  14:35:12</summary>
	public static string FormatDateTimeWithSeconds(DateTime d) =>
		$"{FormatDate(d)}  {d.ToString("HH:mm:ss", CultureInfo.InvariantCulture)}";

	public static string FormatDateTime(DateTime d) =>
		$"{FormatDate(d)}  {d.ToString("HH:mm", CultureInfo.InvariantCulture)}";
}
