namespace Didyar.Domain.Entities;

public class BaseEntity
{
	public DateTime? InsertDateTime { get; set; }

	public DateTime? UpdateDateTime { get; set; }

	public bool IsDeleted { get; set; }

	public DateTime? DeleteDateTime { get; set; }
}
