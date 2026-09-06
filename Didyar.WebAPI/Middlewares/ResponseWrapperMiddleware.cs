using Didyar.Domain.Entities;
using Didyar.Domain.Enums;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Reflection;
using Didyar.Application.ExtensionMethods;

namespace Didyar.WebAPI.Middlewares;

public class ResponseWrapperMiddleware
{
	private readonly RequestDelegate _next;

	public ResponseWrapperMiddleware(RequestDelegate next)
	{
		_next = next;
	}

	public virtual async Task Invoke(HttpContext context, ILogger<ResponseWrapperMiddleware> logger)
	{
		logger.LogInformation("entering pre execution of ResponseWrapperMiddleware for " + context.Request.Path.Value);
		Endpoint endpoint = context.GetEndpoint();
		if (endpoint != null)
		{
			ControllerActionDescriptor metadata = endpoint.Metadata.GetMetadata<ControllerActionDescriptor>();
			if (metadata == null)
			{
				await _next(context);
				return;
			}

			if (context.WebSockets.IsWebSocketRequest)
			{
				await _next(context);
				return;
			}

			bool isSignalRHub = endpoint.Metadata.GetMetadata<HubMetadata>() != null;
			if (isSignalRHub)
			{
				await _next(context);
				return;
			}

			TypeInfo controllerTypeInfo = metadata.ControllerTypeInfo;
			if (typeof(Controller)!.IsAssignableFrom(controllerTypeInfo))
			{
				await _next(context);
				return;
			}

			bool returnsFileResult = false;

			Type returnType = metadata.MethodInfo.ReturnType;

			if (returnType.IsGenericType && returnType.GetGenericTypeDefinition() == typeof(ValueTask<>))
			{
				returnType = returnType.GetGenericArguments()[0];
			}

			if (typeof(FileResult).IsAssignableFrom(returnType))
			{
				returnsFileResult = true;
			}

			if (returnsFileResult)
			{
				await _next(context);
				return;
			}

			var originalBodyStream = context.Response.Body;

			using var memoryStream = new MemoryStream();
			context.Response.Body = memoryStream;

			try
			{
				await _next(context);

				memoryStream.Seek(0, SeekOrigin.Begin);
				var responseBody = await new StreamReader(memoryStream).ReadToEndAsync();
				memoryStream.Seek(0, SeekOrigin.Begin);

				if (context.Response.StatusCode >= 200 && context.Response.StatusCode < 300)
				{
					object parsedData = string.IsNullOrWhiteSpace(responseBody) ? null : TryParseResponse(responseBody);

					var wrappedResponse = new ApiResponse<object>
					{
						IsSuccess = true,
						StatusCode = ResponseStatusCode.Success,
						Message = ResponseStatusCode.Success.ToDisplayName(),
						Data = parsedData
					};

					context.Response.Body = originalBodyStream;
					context.Response.ContentType = "application/json";
					await context.Response.WriteAsJsonAsync(wrappedResponse);
				}
				else
				{
					memoryStream.Seek(0, SeekOrigin.Begin);
					await memoryStream.CopyToAsync(originalBodyStream);
				}
			}
			catch (Exception ex)
			{
				context.Response.Body = originalBodyStream;
				context.Response.StatusCode = StatusCodes.Status500InternalServerError;
				context.Response.ContentType = "application/json";

				var errorResponse = new ApiResponse<string>
				{
					IsSuccess = false,
					StatusCode = ResponseStatusCode.InternalServerError,
					Message = ex.Message,
					Errors = new List<string> { ex.Message }
				};

				await context.Response.WriteAsJsonAsync(errorResponse);
			}
		}
		else
		{
			await _next(context);
		}
	}

	private object TryParseResponse(string responseBody)
	{
		if (bool.TryParse(responseBody, out var boolResult)) return boolResult;
		if (int.TryParse(responseBody, out var intResult)) return intResult;
		if (double.TryParse(responseBody, out var doubleResult)) return doubleResult;

		try
		{
			return System.Text.Json.JsonSerializer.Deserialize<object>(responseBody);
		}
		catch
		{
			return responseBody;
		}
	}
}
