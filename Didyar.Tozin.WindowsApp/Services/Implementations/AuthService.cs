using Didyar.Tozin.WindowsApp.Data;
using Didyar.Tozin.WindowsApp.Models.Api;
using Didyar.Tozin.WindowsApp.Models.Auth;
using Didyar.Tozin.WindowsApp.Services.Interfaces;

namespace Didyar.Tozin.WindowsApp.Services.Implementations;

public class AuthService : IAuthService
{
	private readonly IApiService _api;
	private readonly AuthSession _session;
	private readonly ILocalUserStore _localUsers;
	private readonly IRememberedLoginStore _remembered;

	public AuthService(IApiService api, AuthSession session, ILocalUserStore localUsers, IRememberedLoginStore remembered)
	{
		_api = api;
		_session = session;
		_localUsers = localUsers;
		_remembered = remembered;
	}

	public async Task<ApiResponse<LoginResponse>> LoginAsync(
	string username, string password, bool rememberMe = false, CancellationToken ct = default)
	{
		var request = new LoginRequest
		{
			Username = username,
			Password = password,
			IsDemo = false
		};

		var result = await _api.PostAsync<LoginRequest, LoginResponse>("Account/login", request, ct);

		// ورود آنلاین موفق: کاربر را برای ورودهای بعدیِ آفلاین ذخیره می‌کنیم
		if (result.IsSuccess && result.Data is not null)
		{
			_session.Set(result.Data, username);
			await LocalDatabase.SafeWriteAsync(() => _localUsers.SaveUser(username, password, result.Data.UserInfo));

			// «مرا به خاطر بسپار»
			if (rememberMe && !string.IsNullOrEmpty(result.Data.RefreshToken))
			{
				_remembered.Save(new RememberedLogin(username, result.Data.Token, result.Data.RefreshToken, result.Data.UserInfo));
			}
			else if (_remembered.Load() is { } old &&
					 !string.Equals(old.Username, username, StringComparison.OrdinalIgnoreCase))
			{
				// کاربر دیگری وارد شده و تیک نزده؛ ذخیره‌ی کاربر قبلی نباید بماند
				_remembered.Clear();
			}

			return result;
		}

		// سرور رد کرده (مثلاً رمز اشتباه) ← ورود آفلاین مجاز نیست
		if (!result.IsNetworkError)
			return result;

		// سرور در دسترس نیست ← تلاش برای ورود آفلاین
		var attempt = await LocalDatabase.SafeReadAsync(() => _localUsers.Verify(username, password));

		switch (attempt?.Status)
		{
			case LocalLoginStatus.Success when attempt.User is not null:
				_session.SetOffline(attempt.User, username);
				return ApiResponse<LoginResponse>.Ok(new LoginResponse { UserInfo = attempt.User }, fromLocal: true);

			case LocalLoginStatus.WrongPassword:
				return ApiResponse<LoginResponse>.Fail(
					"نام کاربری یا رمز عبور اشتباه است (ارتباط با سرور برقرار نیست و بررسی به‌صورت آفلاین انجام شد).",
					isNetworkError: true);

			default:
				return ApiResponse<LoginResponse>.Fail(
					"ارتباط با سرور برقرار نیست و این کاربر قبلاً روی این سیستم وارد نشده است. " +
					"اولین ورود هر کاربر باید با اتصال به سرور انجام شود.",
					isNetworkError: true);
		}
	}

	public async Task<bool> TryRestoreAsync(CancellationToken ct = default)
	{
		var saved = _remembered.Load();
		if (saved is null)
			return false;

		var result = await _api.PostAsync<RefreshTokenRequest, RefreshTokenResponse>(
			"Account/RefreshToken",
			new RefreshTokenRequest { Token = saved.Token, RefreshToken = saved.RefreshToken },
			ct);

		if (result.IsSuccess && result.Data is not null && !string.IsNullOrEmpty(result.Data.Token))
		{
			// سرور UserInfo نمی‌دهد؛ از اطلاعات ذخیره‌شده استفاده می‌کنیم
			var login = new LoginResponse
			{
				Token = result.Data.Token,
				RefreshToken = string.IsNullOrEmpty(result.Data.RefreshToken)
					? saved.RefreshToken
					: result.Data.RefreshToken,
				UserInfo = saved.User
			};

			_session.Set(login, saved.Username);
			_remembered.Save(new RememberedLogin(saved.Username, login.Token, login.RefreshToken, saved.User));
			return true;
		}

		// سرور در دسترس نیست ← ورود آفلاین با همان کاربر ذخیره‌شده
		if (result.IsNetworkError)
		{
			_session.SetOffline(saved.User, saved.Username);
			return true;
		}

		// توکن باطل یا منقضی شده ← باید دوباره با رمز وارد شود
		_remembered.Clear();
		return false;
	}

	public void Logout()
	{
		_remembered.Clear();
		_session.Clear();
	}
}