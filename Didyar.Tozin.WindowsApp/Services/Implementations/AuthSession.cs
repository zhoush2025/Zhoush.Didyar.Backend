using Didyar.Tozin.WindowsApp.Models.Auth;

namespace Didyar.Tozin.WindowsApp.Services.Implementations;

public class AuthSession
{
	public string? Token { get; private set; }
	public string? RefreshToken { get; private set; }
	public UserInfo? User { get; private set; }

	public bool IsAuthenticated => !string.IsNullOrEmpty(Token);

	public void Set(LoginResponse login)
	{
		Token = login.Token;
		RefreshToken = login.RefreshToken;
		User = login.UserInfo;
	}

	public void Clear()
	{
		Token = null;
		RefreshToken = null;
		User = null;
	}
}
