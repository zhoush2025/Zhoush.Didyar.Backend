using Didyar.Domain.Constants;
using System.ComponentModel.DataAnnotations;

namespace Didyar.Domain.DTOs.Identity.Users;

public class UserDto
{
	public Guid UserId { get; set; }

	public string Username { get; set; }

	public string Password { get; set; }

	public Guid? RoleId { get; set; }

	public string? FirstName { get; set; }

	public string? LastName { get; set; }

	public string? NationalCode { get; set; }

	public string? Phone { get; set; }

	public string? Email { get; set; }

	public InsertUserPermissionDto Permissions { get; set; }
}
