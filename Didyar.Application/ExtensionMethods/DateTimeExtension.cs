using System.Globalization;

namespace Didyar.Application.ExtensionMethods;

public static class DatetimeExtension
{
	public static string ToPersian(this DateTime? dt)
	{
		if (dt == null)
			return string.Empty;

		DateTime dateTime = Convert.ToDateTime(dt);

		PersianCalendar pc = new PersianCalendar();

		return pc.GetYear(dateTime) + "/" + pc.GetMonth(dateTime).ToString("00") + "/" + pc.GetDayOfMonth(dateTime).ToString("00")
			+ " " + pc.GetHour(dateTime).ToString("00") + ":" + pc.GetMinute(dateTime).ToString("00");
	}

	public static string ToPersian(this DateTime dateTime)
	{
		PersianCalendar pc = new PersianCalendar();

		return pc.GetYear(dateTime) + "/" + pc.GetMonth(dateTime).ToString("00") + "/" + pc.GetDayOfMonth(dateTime).ToString("00")
			+ " " + pc.GetHour(dateTime).ToString("00") + ":" + pc.GetMinute(dateTime).ToString("00");
	}

	public static string ToPersianDateOnly(this DateTime? dt)
	{
		if (dt == null)
			return string.Empty;

		PersianCalendar pc = new PersianCalendar();

		DateTime dateTime = Convert.ToDateTime(dt);

		return pc.GetYear(dateTime) + "/" + pc.GetMonth(dateTime).ToString("00") + "/" + pc.GetDayOfMonth(dateTime).ToString("00");
	}

	public static string ToPersianDateOnly(this DateTime dateTime)
	{
		PersianCalendar pc = new PersianCalendar();

		return pc.GetYear(dateTime) + "/" + pc.GetMonth(dateTime).ToString("00") + "/" + pc.GetDayOfMonth(dateTime).ToString("00");
	}

	public static string ToPersianDate(this string dateString)
	{
		if (DateTime.TryParse(dateString.Replace('-', '/'), out DateTime date))
		{
			PersianCalendar persianCalendar = new PersianCalendar();
			int year = persianCalendar.GetYear(date);
			int month = persianCalendar.GetMonth(date);
			int day = persianCalendar.GetDayOfMonth(date);

			return $"{year:0000}/{month:00}/{day:00}";
		}
		else
		{
			return string.Empty;
		}
	}

	public static string ToGregorianDateOnly(this string persianDate)
	{
		if (string.IsNullOrWhiteSpace(persianDate))
			return null;

		string[] parts = persianDate.Split('/');
		if (parts.Length != 3)
			throw new FormatException("فرمت تاریخ نامعتبر است. فرمت صحیح: YYYY/MM/DD");

		int year = int.Parse(parts[0]);
		int month = int.Parse(parts[1]);
		int day = int.Parse(parts[2]);

		PersianCalendar persianCalendar = new PersianCalendar();
		DateTime datetime = persianCalendar.ToDateTime(year, month, day, 0, 0, 0, 0);

		string result = datetime.ToString("yyyy-MM-dd");

		return result;
	}

	public static DateTime? ToGregorianDateTime(this string persianDateTime)
	{
		if (string.IsNullOrWhiteSpace(persianDateTime))
			return null;

		try
		{
			var parts = persianDateTime.Split(' ');
			string[] dateParts = [];

			if (persianDateTime.Contains("/"))
			{
				dateParts = parts[0].Split('/');
			}
			else
			{
				dateParts = parts[0].Split('-');
			}

			var timeParts = parts.Length > 1 ? parts[1].Split(':') : new[] { "0", "0" };

			int year = int.Parse(dateParts[0]);
			int month = int.Parse(dateParts[1]);
			int day = int.Parse(dateParts[2]);
			int hour = int.Parse(timeParts[0]);
			int minute = int.Parse(timeParts[1]);

			PersianCalendar pc = new PersianCalendar();
			DateTime gregorianDate = new DateTime(year, month, day, hour, minute, 0, pc);

			return gregorianDate;
		}
		catch (Exception ex)
		{
			throw new FormatException("فرمت تاریخ نامعتبر است. فرمت صحیح: YYYY/MM/DD");
		}
	}
}
