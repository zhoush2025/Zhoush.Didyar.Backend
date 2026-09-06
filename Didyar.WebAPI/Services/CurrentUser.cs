using Didyar.Application.Common.Interfaces;
using Didyar.WebAPI.Utils;
using System.Security.Claims;

namespace Didyar.WebAPI.Services;

public class CurrentUser : ICurrentUser
{
	private readonly IHttpContextAccessor _httpContextAccessor;

	public CurrentUser(
		IHttpContextAccessor httpContextAccessor)
	{
		_httpContextAccessor = httpContextAccessor;
	}


	public Guid UserId =>
		_httpContextAccessor.HttpContext?.GetUserId() ?? Guid.Empty;


	public Guid CompanyId =>
		_httpContextAccessor.HttpContext?.GetCompanyId() ?? Guid.Empty;


	public IReadOnlyList<Guid>? GroupIds
	{
		get
		{
			return _httpContextAccessor.HttpContext?.GetGroupIds();
		}
	}
}
