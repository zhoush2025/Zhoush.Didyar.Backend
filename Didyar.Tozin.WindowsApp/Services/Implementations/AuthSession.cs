using Didyar.Tozin.WindowsApp.Models.Auth;

namespace Didyar.Tozin.WindowsApp.Services.Implementations;

public class AuthSession
{
	public string? Token { get; private set; }
	public string? RefreshToken { get; private set; }
	public UserInfo? User { get; private set; }
	public string? Username { get; private set; }

	/// <summary>true یعنی ورود بدون سرور (از دیتابیس لوکال) انجام شده و توکن نداریم.</summary>
	public bool IsOffline { get; private set; }

	/// <summary>داشتن توکن معتبر (فقط ورود آنلاین).</summary>
	public bool IsAuthenticated => !string.IsNullOrEmpty(Token);

	/// <summary>با هر تغییر نشست (ورود، ورود آفلاین، خروج) صدا زده می‌شود.</summary>
	public event Action? Changed;

	public void Set(LoginResponse login, string username)
	{
		Token = login.Token;
		RefreshToken = login.RefreshToken;
		User = login.UserInfo;
		Username = username;
		IsOffline = false;
		Changed?.Invoke();
	}

	public void SetOffline(UserInfo user, string username)
	{
		Token = null;
		RefreshToken = null;
		User = user;
		Username = username;
		IsOffline = true;
		Changed?.Invoke();
	}

	public void Clear()
	{
		Token = null;
		RefreshToken = null;
		User = null;
		Username = null;
		IsOffline = false;
		Changed?.Invoke();
	}
}