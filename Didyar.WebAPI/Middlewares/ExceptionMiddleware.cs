using Didyar.Application.Constants;
using Didyar.Application.ExtensionMethods;
using Didyar.Domain.Entities;
using Didyar.Domain.Enums;

namespace Didyar.WebAPI.Middlewares;

public class ExceptionMiddleware
{
	private readonly RequestDelegate _next;
	private readonly ILogger<ExceptionMiddleware> _logger;

	public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
	{
		_next = next;
		_logger = logger;
	}

	public async Task InvokeAsync(HttpContext context)
	{
		try
		{
			await _next(context);
		}
		catch (AppException ex)
		{
			_logger.LogError(ex, "An application exception occurred.");
			await HandleAppExceptionAsync(context, ex);
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "An unexpected error occurred.");
			await HandleGenericExceptionAsync(context, ex);
		}
	}

	private Task HandleAppExceptionAsync(HttpContext context, AppException ex)
	{
		var response = new ApiResponse<object>
		{
			IsSuccess = false,
			StatusCode = (ResponseStatusCode)ex.StatusCode,
			Message = ex.Message,
			Errors = new List<string> { ex.Message }
		};

		context.Response.ContentType = "application/json";
		context.Response.StatusCode = ex.StatusCode;
		return context.Response.WriteAsJsonAsync(response);
	}

	private Task HandleGenericExceptionAsync(HttpContext context, Exception ex)
	{
		var response = new ApiResponse<object>
		{
			IsSuccess = false,
			StatusCode = ResponseStatusCode.InternalServerError,
			Message = ex.Message,
			Errors = new List<string> { ResponseStatusCode.InternalServerError.ToDisplayName() }
		};

		try
		{
			context.Response.ContentType = "application/json";
			context.Response.StatusCode = StatusCodes.Status500InternalServerError;
			return context.Response.WriteAsJsonAsync(response);
		}
		catch { }

		return context.Response.WriteAsync("Error");
	}
}
