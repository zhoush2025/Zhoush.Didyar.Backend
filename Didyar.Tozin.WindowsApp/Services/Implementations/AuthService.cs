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

	public AuthService(IApiService api, AuthSession session, ILocalUserStore localUsers)
	{
		_api = api;
		_session = session;
		_localUsers = localUsers;
	}

	public async Task<ApiResponse<LoginResponse>> LoginAsync(
		string username, string password, CancellationToken ct = default)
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

	public void Logout() => _session.Clear();
}