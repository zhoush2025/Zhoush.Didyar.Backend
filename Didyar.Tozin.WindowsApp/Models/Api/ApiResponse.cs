namespace Didyar.Tozin.WindowsApp.Models.Api;

public class ApiResponse<T>
{
	public bool IsSuccess { get; set; }
	public ResponseStatusCode StatusCode { get; set; }
	public string Message { get; set; } = string.Empty;
	public T? Data { get; set; }
	public List<string> Errors { get; set; } = new();

	public static ApiResponse<T> Fail(string message, ResponseStatusCode statusCode = ResponseStatusCode.InternalServerError) =>
		new()
		{
			IsSuccess = false,
			StatusCode = statusCode,
			Message = message,
			Errors = new List<string> { message }
		};

	public string GetErrorText() =>
		Errors.Count > 0 ? string.Join(Environment.NewLine, Errors) : Message;
}
