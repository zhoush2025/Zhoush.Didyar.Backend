using Didyar.Domain.Constants;
using System.ComponentModel.DataAnnotations;

namespace Didyar.Domain.DTOs.Identity.Users;

public class InsertUserDto
{
	[Required(ErrorMessage = ValidationMessages.RequiredMessage)]
	public string Username { get; set; }

	public string? Password { get; set; }

	public Guid? RoleId { get; set; }

	public string FirstName { get; set; }

	public string LastName { get; set; }

	public string? FatherName { get; set; }

	public string? NationalCode { get; set; }

	public string? Phone { get; set; }

	public string? Email { get; set; }

	public string? Address { get; set; }

	public InsertUserPermissionDto Permissions { get; set; }
}

public class InsertUserPermissionDto
{
	public List<Guid> RoleIds { get; set; }

	//public List<Guid> GroupIds { get; set; }

	public List<Guid> DepartmentIds { get; set; }
}

public class InsertUserResultDto
{
	public Guid UserId { get; set; }
}
