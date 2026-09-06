using Didyar.Domain.DTOs.Identity.Users;

namespace Didyar.Domain.DTOs.Identity.Account;

public class LoginUserResultDto
{
	public string Token { get; set; }

	public string RefreshToken { get; set; }

	public InfoUserDto UserInfo { get; set; }
}
