namespace Didyar.Domain.DTOs.Identity.Persons;

public class PersonListDto
{
	public Guid PersonId { get; set; }

	public required string FirstName { get; set; }

	public required string LastName { get; set; }

	public string FullName
	{
		get
		{
			return $"{FirstName} {LastName}";
		}
	}

	public string? PersonnelCode { get; set; }

	public string? PhoneNumber { get; set; }

	public string? NationalCode { get; set; }

	public string? Email { get; set; }

	public string HasUserStatus
	{
		get
		{
			return HasUser ? "دارد" : "ندارد";
		}
	}

	public bool HasUser { get; set; }
}
