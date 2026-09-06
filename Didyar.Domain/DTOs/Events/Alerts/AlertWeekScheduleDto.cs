namespace Didyar.Domain.DTOs.Events.Alerts;

public class AlertWeekScheduleDto
{
	public int DayOfWeek { get; set; }

	public string FromHour { get; set; }

	public string ToHour { get; set; }
}
