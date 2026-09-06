namespace Didyar.Domain.Entities.System;

public class Shift : BaseEntity
{
	public Guid ShiftId { get; set; }

	public required string Name { get; set; }

	public Guid CompanyId { get; set; }


	public virtual ICollection<ShiftSchedule> Schedules { get; set; }
}
