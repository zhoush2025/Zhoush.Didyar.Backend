using Didyar.Tozin.WindowsApp.Models.Api;
using Didyar.Tozin.WindowsApp.Models.Auth;
using Didyar.Tozin.WindowsApp.Services.Interfaces;

namespace Didyar.Tozin.WindowsApp.Services.Implementations;

public class AuthService : IAuthService
{
	private readonly IApiService _api;
	private readonly AuthSession _session;

	public AuthService(IApiService api, AuthSession session)
	{
		_api = api;
		_session = session;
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

		if (result.IsSuccess && result.Data is not null)
			_session.Set(result.Data);

		return result;
	}

	public void Logout() => _session.Clear();
}
