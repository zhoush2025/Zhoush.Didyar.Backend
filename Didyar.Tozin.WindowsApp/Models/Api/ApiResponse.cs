using System.Text.Json.Serialization;

namespace Didyar.Tozin.WindowsApp.Models.Api;

public class ApiResponse<T>
{
	public bool IsSuccess { get; set; }
	public ResponseStatusCode StatusCode { get; set; }
	public string Message { get; set; } = string.Empty;
	public T? Data { get; set; }
	public List<string> Errors { get; set; } = new();

	/// <summary>true یعنی مشکل از ارتباط بود (قطع شبکه، Timeout، سرور در دسترس نیست)، نه رد شدن درخواست توسط سرور.</summary>
	[JsonIgnore] public bool IsNetworkError { get; set; }

	/// <summary>true یعنی این پاسخ از دیتابیس لوکال آمده، نه سرور.</summary>
	[JsonIgnore] public bool IsFromLocal { get; set; }

	public static ApiResponse<T> Fail(
		string message,
		ResponseStatusCode statusCode = ResponseStatusCode.InternalServerError,
		bool isNetworkError = false) =>
		new()
		{
			IsSuccess = false,
			StatusCode = statusCode,
			Message = message,
			Errors = new List<string> { message },
			IsNetworkError = isNetworkError
		};

	public static ApiResponse<T> Ok(T data, bool fromLocal = false) =>
		new()
		{
			IsSuccess = true,
			StatusCode = ResponseStatusCode.Success,
			Data = data,
			IsFromLocal = fromLocal
		};

	public string GetErrorText() =>
		Errors.Count > 0 ? string.Join(Environment.NewLine, Errors) : Message;
}