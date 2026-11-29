using Didyar.Tozin.WindowsApp.Helpers;
using Didyar.Tozin.WindowsApp.Services.Interfaces;
using System.Net.Http;
using System.Net;
using System.Text.Json;
using Didyar.Tozin.WindowsApp.Models.Api;
using System.Net.Http.Json;

namespace Didyar.Tozin.WindowsApp.Services.Implementations;

public class ApiService : IApiService
{
	private readonly HttpClient _http;

	public ApiService(HttpClient http)
	{
		_http = http;
	}

	public async Task<ApiResponse<T>> GetAsync<T>(string url, CancellationToken ct = default)
	{
		try
		{
			using var response = await _http.GetAsync(url, ct);
			return await ReadResponse<T>(response, ct);
		}
		catch (Exception ex)
		{
			return HandleException<T>(ex);
		}
	}

	public async Task<ApiResponse<TResponse>> PostAsync<TRequest, TResponse>(
		string url, TRequest body, CancellationToken ct = default)
	{
		try
		{
			using var response = await _http.PostAsJsonAsync(url, body, JsonDefaults.Options, ct);
			return await ReadResponse<TResponse>(response, ct);
		}
		catch (Exception ex)
		{
			return HandleException<TResponse>(ex);
		}
	}

	private static async Task<ApiResponse<T>> ReadResponse<T>(HttpResponseMessage response, CancellationToken ct)
	{
		var raw = await response.Content.ReadAsStringAsync(ct);

		// 1) تلاش برای خواندن بدنه به شکل ApiResponse<T> (چه موفق، چه خطا)
		if (!string.IsNullOrWhiteSpace(raw))
		{
			try
			{
				var parsed = JsonSerializer.Deserialize<ApiResponse<T>>(raw, JsonDefaults.Options);
				if (parsed is not null)
				{
					parsed.Errors ??= new List<string>();
					return parsed;
				}
			}
			catch (JsonException)
			{
				// بدنه با ساختار ApiResponse نمی‌خواند، می‌ریم سراغ خطای عمومی
			}
		}

		// 2) بدنه خالی یا نامعتبر
		if (response.IsSuccessStatusCode)
			return ApiResponse<T>.Fail("ساختار پاسخ سرور نامعتبر است.");

		return ApiResponse<T>.Fail(
			string.IsNullOrWhiteSpace(response.ReasonPhrase) ? "خطای نامشخص از سمت سرور" : response.ReasonPhrase,
			MapHttpStatus(response.StatusCode),
			isNetworkError: response.StatusCode is
				HttpStatusCode.BadGateway or HttpStatusCode.ServiceUnavailable or HttpStatusCode.GatewayTimeout);
	}

	private static ResponseStatusCode MapHttpStatus(HttpStatusCode code) => code switch
	{
		HttpStatusCode.BadRequest => ResponseStatusCode.BadRequest,
		HttpStatusCode.Forbidden => ResponseStatusCode.FormValidationFailed,
		HttpStatusCode.NotFound => ResponseStatusCode.NotFound,
		_ => ResponseStatusCode.InternalServerError
	};

	private static ApiResponse<T> HandleException<T>(Exception ex) => ex switch
	{
		OperationCanceledException => ApiResponse<T>.Fail("زمان درخواست به پایان رسید.", isNetworkError: true),
		HttpRequestException => ApiResponse<T>.Fail("ارتباط با سرور برقرار نشد.", isNetworkError: true),
		JsonException => ApiResponse<T>.Fail("ساختار پاسخ سرور نامعتبر است."),
		_ => ApiResponse<T>.Fail(ex.Message)
	};
}
