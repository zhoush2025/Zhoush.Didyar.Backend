using System.ComponentModel.DataAnnotations;

namespace Didyar.Domain.DTOs.Identity.Users;

public class UserListDto
{
	public Guid UserId { get; set; }

	public string Username { get; set; }

	public string? FullName { get; set; }

	public string? PhoneNumber { get; set; }

	public string? Email { get; set; }

	public string? Role { get; set; }

	public string? NationalCode { get; set; }
}
