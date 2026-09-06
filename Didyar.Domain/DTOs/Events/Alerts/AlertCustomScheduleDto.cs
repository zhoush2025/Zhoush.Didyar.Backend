namespace Didyar.Domain.DTOs.Events.Alerts;

public class AlertCustomScheduleDto
{
	public string? DateFrom { get; set; }

	public string? DateTo { get; set; }

	public string? FromHour { get; set; }

	public string? ToHour { get; set; }
}
