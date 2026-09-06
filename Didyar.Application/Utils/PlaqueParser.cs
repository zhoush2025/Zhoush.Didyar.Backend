using System.Text.RegularExpressions;

namespace Didyar.Application.Utils;

public static class PlaqueHelper
{
	public static (string? P1, string? P2, string? P3, string? P4) Parse(string? plaque)
	{
		if (string.IsNullOrWhiteSpace(plaque))
			return (null, null, null, null);

		var cleaned = plaque.Replace(" ", "").Trim();

		// الگوی انعطاف‌پذیر: تا 2 رقم، سپس 1 حرف فارسی، سپس تا 3 رقم، سپس تا 2 رقم
		var match = Regex.Match(cleaned, @"^(?<p1>\d{1,2})?(?<p2>[\u0600-\u06FF])?(?<p3>\d{1,3})?(?<p4>\d{1,2})?$");

		if (!match.Success) return (null, null, null, null);

		string? g(string name) =>
			match.Groups[name].Success && !string.IsNullOrWhiteSpace(match.Groups[name].Value)
				? match.Groups[name].Value
				: null;

		return (g("p1"), g("p2"), g("p3"), g("p4"));
	}

	public static int CalculatePlaqueDiff(string plaque1, string plaque2)
	{
		if (string.IsNullOrWhiteSpace(plaque1) || string.IsNullOrWhiteSpace(plaque2))
			return 0;

		var diff = 0;

		// P1 : دو کاراکتر اول
		diff += GetCharDiff(plaque1, plaque2, 0);
		diff += GetCharDiff(plaque1, plaque2, 1);

		// P2 : کاراکتر سوم
		diff += GetCharDiff(plaque1, plaque2, 2);

		// P3 : سه کاراکتر بعدی
		diff += GetCharDiff(plaque1, plaque2, 3);
		diff += GetCharDiff(plaque1, plaque2, 4);
		diff += GetCharDiff(plaque1, plaque2, 5);

		// P4 : دو کاراکتر آخر
		diff += GetCharDiff(plaque1, plaque2, 6);
		diff += GetCharDiff(plaque1, plaque2, 7);

		return diff;
	}


	private static int GetCharDiff(string value1, string value2, int index)
	{
		if (value1.Length <= index || value2.Length <= index)
			return 0;

		return value1[index] != value2[index] ? 1 : 0;
	}

	public static string PadRightOrDash(string value, int length)
	{
		value = value ?? "";
		return value.PadRight(length, '-');
	}
}
