using System.Globalization;
using System.Text.RegularExpressions;

namespace Didyar.Tozin.WindowsApp.Helpers;

/// <summary>
/// استخراج وزن از یک فریم متنی باسکول. نمونه‌ها: «ST,GS,+  1234.5kg» ، «=0001234» ، «WT:  12340 kg».
/// اگر در فریم چند عدد باشد، عددی که بیشترین رقم را دارد به‌عنوان وزن در نظر گرفته می‌شود.
/// </summary>
public static partial class ScaleFrameParser
{
	[GeneratedRegex(@"\d+(?:\.\d+)?")]
	private static partial Regex NumberRegex();

	// فریم پیوسته‌ی بدون جداکننده، مثل «P- 00001P- 00001»: حرف P/p ، علامت، فاصله، دقیقاً ۵ رقم
	[GeneratedRegex(@"[Pp]\s*([+-])\s*(\d{5})")]
	private static partial Regex ContinuousFrameRegex();

	/// <summary>
	/// آخرین فریم کامل از یک رشته‌ی پیوسته را برمی‌گرداند. consumedLength تعداد کاراکترهایی است
	/// که تا انتهای آن فریم مصرف شده‌اند (باقی‌مانده‌ی ناقص برای دریافت بعدی می‌ماند).
	/// </summary>
	public static bool TryParseContinuous(string text, out decimal weight, out string raw, out int consumedLength)
	{
		weight = 0;
		raw = string.Empty;
		consumedLength = 0;

		Match? last = null;
		foreach (Match m in ContinuousFrameRegex().Matches(text))
			last = m;

		if (last is null)
			return false;

		weight = decimal.Parse(last.Groups[2].Value, CultureInfo.InvariantCulture);
		if (last.Groups[1].Value == "-")
			weight = -weight;

		raw = last.Value;
		consumedLength = last.Index + last.Length;
		return true;
	}

	public static bool TryParseWeight(string frame, out decimal weight)
	{
		weight = 0;

		// ارقام فارسی/عربی احتمالی به انگلیسی، ویرگول اعشار به نقطه
		var text = frame.Replace(',', '.');

		string? best = null;
		var bestDigits = 0;

		foreach (Match m in NumberRegex().Matches(text))
		{
			var digits = m.Value.Count(char.IsDigit);
			if (digits > bestDigits)
			{
				best = m.Value;
				bestDigits = digits;
			}
		}

		if (best is null || !decimal.TryParse(best, NumberStyles.Float, CultureInfo.InvariantCulture, out weight))
			return false;

		// علامت منفی (مثلاً وزن منفی بعد از تارا)
		var index = text.IndexOf(best, StringComparison.Ordinal);
		if (index > 0 && text[..index].TrimEnd().EndsWith('-'))
			weight = -weight;

		return true;
	}
}