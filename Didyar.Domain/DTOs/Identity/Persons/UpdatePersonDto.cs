namespace Didyar.Domain.DTOs.Identity.Persons;

public class UpdatePersonDto : InsertPersonDto
{ 
	public Guid PersonId { get; set; }
}
