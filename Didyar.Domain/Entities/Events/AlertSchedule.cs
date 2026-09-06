using System.ComponentModel.DataAnnotations.Schema;

namespace Didyar.Domain.Entities.Events;

public class AlertSchedule
{
	public Guid AlertScheduleId { get; set; }

	public Guid AlertId { get; set; }

	public int? DayOfWeek { get; set; }

	public DateTime? FromDate { get; set; }

	public DateTime? ToDate { get; set; }

	public string? FromHour { get; set; }

	public string? ToHour { get; set; }

	[ForeignKey(nameof(AlertId))]
	public virtual Alert Alert { get; set; }
}
