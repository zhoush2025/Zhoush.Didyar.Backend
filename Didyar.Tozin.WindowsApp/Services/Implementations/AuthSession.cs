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

	/// <summary>وقتی توکن باطل شده و رفرش هم ممکن نیست (از هر ترد ممکن است صدا زده شود).</summary>
	public event Action? SessionExpired;

	private int _expiredRaised;

	public void RaiseSessionExpired()
	{
		// فقط یک‌بار برای هر نشست، حتی اگر چند درخواست هم‌زمان ۴۰۱ بگیرند
		if (Interlocked.Exchange(ref _expiredRaised, 1) == 1)
			return;

		SessionExpired?.Invoke();
	}

	public void Set(LoginResponse login, string username)
	{
		Token = login.Token;
		RefreshToken = login.RefreshToken;
		User = login.UserInfo;
		Username = username;
		IsOffline = false;

		Interlocked.Exchange(ref _expiredRaised, 0);
		Changed?.Invoke();
	}

	public void UpdateTokens(string token, string refreshToken)
	{
		Token = token;
		RefreshToken = refreshToken;
	}

	public void SetOffline(UserInfo user, string username)
	{
		Token = null;
		RefreshToken = null;
		User = user;
		Username = username;
		IsOffline = true;

		Interlocked.Exchange(ref _expiredRaised, 0);
		Changed?.Invoke();
	}

	public void Clear()
	{
		Token = null;
		RefreshToken = null;
		User = null;
		Username = null;
		IsOffline = false;

		Interlocked.Exchange(ref _expiredRaised, 0);
		Changed?.Invoke();
	}
}