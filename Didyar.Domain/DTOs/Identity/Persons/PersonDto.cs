namespace Didyar.Domain.DTOs.Identity.Persons;

public class PersonDto
{
	public Guid PersonId { get; set; }

	public string FirstName { get; set; }

	public string LastName { get; set; }

	public string PersonnelCode { get; set; }

	public string? PhoneNumber { get; set; }

	public string? NationalCode { get; set; }

	public string? Email { get; set; }

	public List<string> Photos { get; set; }

	public List<Guid> DepartmentIds { get; set; }
}
