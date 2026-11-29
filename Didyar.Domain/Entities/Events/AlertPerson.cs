using Didyar.Domain.Entities.Identity;
using Didyar.Domain.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Didyar.Domain.Entities.Events;

public class AlertPerson
{
	public Guid AlertPersonId { get; set; }

	public Guid AlertId { get; set; }

	public AlertRecipientType RecipientType { get; set; }
		= AlertRecipientType.Person;

	public Guid? PersonId { get; set; }


	[ForeignKey(nameof(AlertId))]
	public virtual Alert Alert { get; set; }

	[ForeignKey(nameof(PersonId))]
	public virtual Person? Person { get; set; }
}
