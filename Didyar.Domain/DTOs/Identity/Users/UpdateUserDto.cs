namespace Didyar.Domain.DTOs.Identity.Users;

public class UpdateUserDto : InsertUserDto
{
	public Guid UserId { get; set; }

	public bool ChangePassword { get; set; }

	public string? OldPassword { get; set; }

	public string? NewPassword { get; set; }
}

public class UpdateUserResultDto : InsertUserResultDto
{
}