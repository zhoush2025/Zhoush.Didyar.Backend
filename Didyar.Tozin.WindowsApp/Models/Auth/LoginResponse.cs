namespace Didyar.Tozin.WindowsApp.Models.Auth;

public class LoginResponse
{
	public string Token { get; set; } = string.Empty;
	public string RefreshToken { get; set; } = string.Empty;
	public UserInfo UserInfo { get; set; } = new();
}
