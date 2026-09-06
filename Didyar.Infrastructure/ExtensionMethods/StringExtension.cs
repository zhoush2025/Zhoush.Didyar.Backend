namespace Didyar.Infrastructure.ExtensionMethods;

public static class StringExtension
{
	public static bool HasValue(this string value, bool ignoreWhiteSpace = true)
	{
		if (!ignoreWhiteSpace)
		{
			return !string.IsNullOrEmpty(value);
		}

		return !string.IsNullOrWhiteSpace(value);
	}

	public static string Fa2En(this string str)
	{
		return str.Replace("۰", "0").Replace("۱", "1").Replace("۲", "2")
			.Replace("۳", "3")
			.Replace("۴", "4")
			.Replace("۵", "5")
			.Replace("۶", "6")
			.Replace("۷", "7")
			.Replace("۸", "8")
			.Replace("۹", "9")
			.Replace("٠", "0")
			.Replace("١", "1")
			.Replace("٢", "2")
			.Replace("٣", "3")
			.Replace("٤", "4")
			.Replace("٥", "5")
			.Replace("٦", "6")
			.Replace("٧", "7")
			.Replace("٨", "8")
			.Replace("٩", "9");
	}

	public static string FixPersianChars(this string str)
	{
		return str.Replace("ﮎ", "ک").Replace("ﮏ", "ک").Replace("ﮐ", "ک")
			.Replace("ﮑ", "ک")
			.Replace("ك", "ک")
			.Replace("ي", "ی")
			.Replace("\u00a0", " ")
			.Replace("\u200c", " ")
			.Replace("ھ", "ه");
	}
}
