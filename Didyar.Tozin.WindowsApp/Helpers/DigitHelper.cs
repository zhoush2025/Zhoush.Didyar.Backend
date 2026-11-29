using System.Text;

namespace Didyar.Tozin.WindowsApp.Helpers;

public static class DigitHelper
{
	/// <summary>فقط ارقام انگلیسی نگه می‌دارد؛ ارقام فارسی و عربی به انگلیسی تبدیل می‌شوند.</summary>
	public static string NormalizeDigits(string? input)
	{
		if (string.IsNullOrEmpty(input))
			return string.Empty;

		var sb = new StringBuilder(input.Length);
		foreach (var c in input)
		{
			if (c is >= '0' and <= '9')
				sb.Append(c);
			else if (c is >= '\u06F0' and <= '\u06F9')   // فارسی
				sb.Append((char)('0' + (c - '\u06F0')));
			else if (c is >= '\u0660' and <= '\u0669')   // عربی
				sb.Append((char)('0' + (c - '\u0660')));
		}
		return sb.ToString();
	}
}