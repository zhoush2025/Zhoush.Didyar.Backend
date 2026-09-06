using System.ComponentModel.DataAnnotations.Schema;

namespace Didyar.Domain.Entities.System;

public class BasicData : BaseEntity
{
	public Guid BasicDataId { get; set; }

	public Guid BasicDataTypeId { get; set; }

	public required string Text { get; set; }

	public string? Code { get; set; }

	public Guid? CompanyId { get; set; }


	[ForeignKey(nameof(BasicDataTypeId))]
	public virtual BasicDataType BasicDataType { get; set; }
}
