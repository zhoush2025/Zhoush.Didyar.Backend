namespace Didyar.Domain.Entities.System;

public class BasicDataType : BaseEntity
{
	public Guid BasicDataTypeId { get; set; }

	public required string Code { get; set; }

	public required string Title { get; set; }
}
