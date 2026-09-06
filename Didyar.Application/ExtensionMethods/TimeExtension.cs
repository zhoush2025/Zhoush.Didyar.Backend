namespace Didyar.Application.ExtensionMethods;

public static class TimeExtension
{
	public static string ToPersianDuration(this int totalMinutes)
	{
		if (totalMinutes <= 0)
			return "---";

		int days = totalMinutes / (24 * 60);
		int hours = (totalMinutes % (24 * 60)) / 60;
		int minutes = totalMinutes % 60;

		var parts = new List<string>();

		if (days > 0)
			parts.Add($"{days} روز");

		if (hours > 0)
			parts.Add($"{hours} ساعت");

		if (minutes > 0)
			parts.Add($"{minutes} دقیقه");

		return string.Join(" و ", parts);
	}
}
