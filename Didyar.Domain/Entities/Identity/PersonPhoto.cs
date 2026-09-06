using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Didyar.Domain.Entities.Identity;

public class PersonPhoto
{
	[Key]
	public Guid PersonPhotoId { get; set; }

	public Guid PersonId { get; set; }

	public string Photo { get; set; }


	[ForeignKey(nameof(PersonId))]
	public virtual Person Person { get; set; }
}
