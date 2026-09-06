using System.ComponentModel.DataAnnotations;

namespace Didyar.Domain.Entities.Core;

public class Object : BaseEntity
{
	[Key]
	public Guid ObjectId { get; set; }

	public string Name { get; set; }

	public string Code { get; set; }

	public string WeightFileName { get; set; }

	public bool IsEevent { get; set; }
}
