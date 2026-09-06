using Didyar.Domain.Enums;

namespace Didyar.Domain.Entities.Events;

public class Alert : BaseEntity
{
	public Guid AlertId { get; set; }

	public string? Title { get; set; }

	public string? Description { get; set; }

	public AlertApplicationType ApplicationType { get; set; } = AlertApplicationType.PlaquDetection;

	public Guid CompanyId { get; set; }


	public virtual List<AlertPerson> Persons { get; set; }
	public virtual List<AlertNotificationType> NotificationTypes { get; set; }
	public virtual List<AlertDetail> Details { get; set; }
	public virtual List<AlertSchedule> Schedules { get; set; }
}
