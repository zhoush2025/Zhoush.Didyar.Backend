using System.ComponentModel.DataAnnotations;

namespace Didyar.Domain.Entities.Core;

public class Province : BaseEntity
{
	[Key]
	public Guid ProvinceId { get; set; }

	/// <summary>
	/// نام استان
	/// </summary>
	public required string Name { get; set; }


	public virtual ICollection<ProvincePlaqueCode> ProvincePlaqueCodes { get; set; }
}
