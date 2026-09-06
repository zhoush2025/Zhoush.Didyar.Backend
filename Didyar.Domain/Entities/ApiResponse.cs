using Didyar.Domain.Enums;

namespace Didyar.Domain.Entities;

public class ApiResponse<T>
{
	public ApiResponse()
	{
		Errors = new List<string>();
	}

	public bool IsSuccess { get; set; }
	public ResponseStatusCode StatusCode { get; set; }
	public string Message { get; set; }
	public T Data { get; set; }
	public List<string> Errors { get; set; }
}
