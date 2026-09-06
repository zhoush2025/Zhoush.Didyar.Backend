namespace Didyar.Application.Utils;

public static class DateTimeHelper
{
	public static string FormatDuration(int? totalMinutes)
	{
		if (!totalMinutes.HasValue || totalMinutes <= 0)
			return "---";

		int days = totalMinutes.Value / (24 * 60);
		int hours = (totalMinutes.Value % (24 * 60)) / 60;
		int minutes = totalMinutes.Value % 60;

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
