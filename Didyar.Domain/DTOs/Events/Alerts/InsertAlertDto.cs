using Didyar.Domain.Enums;

namespace Didyar.Domain.DTOs.Events.Alerts;

public class InsertAlertDto
{
	public AlertApplicationType ApplicationType { get; set; }

	public string? Title { get; set; }

	public string? Description { get; set; }

	public List<Guid> PersonIds { get; set; }

	public List<AlertNotificationTypes> NotificationTypes { get; set; }

	public Guid? SmsTemplateId { get; set; }

	public List<AlertDetailDto> Details { get; set; }

	public List<AlertWeekScheduleDto> WeekSchedules { get; set; }

	public List<AlertCustomScheduleDto> CustomSchedules { get; set; }
}
