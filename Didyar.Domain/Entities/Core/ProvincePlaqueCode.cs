using System.ComponentModel.DataAnnotations;

namespace Didyar.Domain.Entities.Core;

public class ProvincePlaqueCode
{
	[Key]
	public Guid ProvincePlaqueCodeId { get; set; }

	/// <summary>
	/// شناسه استان
	/// </summary>
	public Guid ProvinceId { get; set; }

	/// <summary>
	/// کد پلاک استان
	/// </summary>
	public required string Code { get; set; }


	public virtual Province Province { get; set; }
}
