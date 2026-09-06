using Didyar.WebAPI.Utils;
using System.Security.Claims;

namespace Didyar.WebAPI.Middlewares;

public class JwtMiddleware
{
	private readonly RequestDelegate _next;
	private IConfiguration _config;

	public JwtMiddleware(RequestDelegate next, IConfiguration config)
	{
		_next = next;
		_config = config;
	}

	public async Task Invoke(HttpContext context)
	{
		var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
		if (token != null)
		{
			bool tokenIsValid = TokenManager.CheckTokenIsValid(token, _config);
			if (tokenIsValid)
			{
				var principals = TokenManager.GetPrincipalFromExpiredToken(token, _config);
				if (principals != null)
				{
					var name = principals.Claims?.FirstOrDefault(x => x.Type == ClaimTypes.Name)?.Value;

					var userIdClaimValue = principals.Claims?.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;

					var userId = Guid.Empty;

					try
					{
						userId = Guid.Parse(userIdClaimValue ?? string.Empty);
					}
					catch { }
					
					context.Items["UserId"] = userId;
					context.Items["RefreshTokenValidTime"] = principals.FindFirstValue("RefreshTokenValidTime");
					context.Items["UserType"] = principals.FindFirstValue("UserType");
					context.Items["Name"] = name;
				}
			}
		}
		await _next(context);
	}
}
