using Didyar.Domain.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Didyar.Domain.Entities.Events;

public class AlertNotificationType
{
	public Guid AlertNotificationTypeId { get; set; }

	public Guid AlertId { get; set; }

	public AlertNotificationTypes NotificationType { get; set; }

	[ForeignKey(nameof(AlertId))]
	public virtual Alert Alert { get; set; }
}
