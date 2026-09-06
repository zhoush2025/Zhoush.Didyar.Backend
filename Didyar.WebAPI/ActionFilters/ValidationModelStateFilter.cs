using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Didyar.Domain.Entities;
using Didyar.Domain.Enums;
using Didyar.Application.ExtensionMethods;

namespace Didyar.WebAPI.ActionFilters;

public class ValidationModelStateFilter : IActionFilter
{
	public void OnActionExecuting(ActionExecutingContext context)
	{
		if (!context.ModelState.IsValid)
		{
			var errors = context.ModelState
				.Where(ms => ms.Value.Errors.Any())
				.Select(ms => string.Join(',', ms.Value.Errors.Select(e => e.ErrorMessage).ToArray()))
				.ToList();

			var response = new ApiResponse<object>
			{
				IsSuccess = false,
				StatusCode = ResponseStatusCode.FormValidationFailed,
				Message = ResponseStatusCode.FormValidationFailed.ToDisplayName(),
				Errors = errors
			};

			context.Result = new JsonResult(response)
			{
				StatusCode = StatusCodes.Status400BadRequest
			};
		}
	}

	public void OnActionExecuted(ActionExecutedContext context)
	{
		// Do nothing
	}
}