using System.ComponentModel.DataAnnotations;

namespace Didyar.Domain.Entities.Core;

public class PlaqueType : BaseEntity
{
	/// <summary>
	/// شناسه نوع پلاک
	/// </summary>
	[Key]
	public Guid PlaqueTypeId { get; set; }

	/// <summary>
	/// نام پلاک
	/// </summary>
	public required string Name { get; set; }

	/// <summary>
	/// الگوی دو رقم اول
	/// </summary>
	public string? P1 { get; set; }

	/// <summary>
	/// الگوی حرف
	/// </summary>
	public string? P2 { get; set; }

	/// <summary>
	/// الگوی سه رقم
	/// </summary>
	public string? P3 { get; set; }

	/// <summary>
	/// الگوی دو رقم آخر
	/// </summary>
	public string? P4 { get; set; }
}
