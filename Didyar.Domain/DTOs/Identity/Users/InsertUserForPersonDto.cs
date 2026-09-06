using Didyar.Domain.Constants;
using System.ComponentModel.DataAnnotations;

namespace Didyar.Domain.DTOs.Identity.Users;

public class InsertUserForPersonDto
{
	public Guid PersonId { get; set; }

	[Required(ErrorMessage = ValidationMessages.RequiredMessage)]
	public string Username { get; set; }

	public string? Password { get; set; }

	public Guid RoleId { get; set; }
}
