using Didyar.Application.Repositories.Data;
using Didyar.Domain.DTOs.Data.Dashboard;
using Didyar.WebAPI.Attributes;
using Didyar.WebAPI.Utils;
using Microsoft.AspNetCore.Mvc;

namespace Didyar.WebAPI.Controllers;

[Route("[controller]")]
[ApiController]
[JwtAuthorize]
public class DashboardController : ControllerBase
{
	private readonly IDashboardRepository _dashboardRepository;

	public DashboardController(IDashboardRepository dashboardRepository)
	{
		_dashboardRepository = dashboardRepository;
	}

	[HttpPost("[action]")]
	public async ValueTask<DashboardDataDto> GetData()
	{
		var companyId = HttpContext.GetCompanyId();

		var result = await _dashboardRepository.GetDashboardData(companyId);

		return result;
	}
}
