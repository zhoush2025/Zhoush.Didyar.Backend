using Didyar.Tozin.WindowsApp.Models.Api;
using Didyar.Tozin.WindowsApp.Models.Auth;

namespace Didyar.Tozin.WindowsApp.Services.Interfaces;

public interface IAuthService
{
	Task<ApiResponse<LoginResponse>> LoginAsync(
		string username, string password, bool rememberMe = false, CancellationToken ct = default);

	/// <summary>ورود خودکار با اطلاعات «مرا به خاطر بسپار». اگر چیزی ذخیره نشده باشد false.</summary>
	Task<bool> TryRestoreAsync(CancellationToken ct = default);

	void Logout();
}
