using Didyar.Tozin.WindowsApp.Models.Api;

namespace Didyar.Tozin.WindowsApp.Services.Interfaces;

public interface IApiService
{
	Task<ApiResponse<T>> GetAsync<T>(string url, CancellationToken ct = default);

	Task<ApiResponse<TResponse>> PostAsync<TRequest, TResponse>(
		string url, TRequest body, CancellationToken ct = default);
}
