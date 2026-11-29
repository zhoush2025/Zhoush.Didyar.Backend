using Didyar.Tozin.WindowsApp.Models.Api;
using Didyar.Tozin.WindowsApp.Models.Auth;

namespace Didyar.Tozin.WindowsApp.Services.Interfaces;

public interface IAuthService
{
	Task<ApiResponse<LoginResponse>> LoginAsync(string username, string password, CancellationToken ct = default);

	void Logout();
}
