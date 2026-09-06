namespace Didyar.Domain.DTOs.Identity.Persons;

public class InsertPersonDto
{
	public required string FirstName { get; set; }

	public required string LastName { get; set; }

	public string? PersonnelCode { get; set; }

	public string? PhoneNumber { get; set; }

	public string? NationalCode { get; set; }

	public string? Email { get; set; }

	public List<string> Photos { get; set; }

	public List<Guid> DepartmentIds { get; set; }
}
