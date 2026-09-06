using System.ComponentModel.DataAnnotations.Schema;

namespace Didyar.Domain.Entities.System;

public class ShiftSchedule
{
	public Guid ShiftScheduleId { get; set; }

	public Guid ShiftId { get; set; }

	public int DayIndex { get; set; }

	public string FromHour { get; set; }

	public string ToHour { get; set; }


	[ForeignKey(nameof(ShiftId))]	
	public virtual Shift Shift { get; set; }
}
