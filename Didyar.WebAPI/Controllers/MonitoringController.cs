using Didyar.Application.Repositories.Core;
using Didyar.Domain.DTOs.Data.Monitoing;
using Didyar.Domain.DTOs.System.Groups;
using Didyar.WebAPI.Attributes;
using Didyar.WebAPI.Utils;
using Microsoft.AspNetCore.Mvc;

namespace Didyar.WebAPI.Controllers;

[Route("[controller]")]
[ApiController]
[JwtAuthorize]
public class MonitoringController : ControllerBase
{
	private readonly IGateRepository _gateRepository;

	public MonitoringController(IGateRepository gateRepository)
	{
		_gateRepository = gateRepository;
	}

	[HttpGet("[action]")]
	public async ValueTask<List<GetMonitoringGateListDto>> GetGates()
	{
		Guid companyId = HttpContext.GetCompanyId();

		var result = await _gateRepository.GetMonitoringGateLists(companyId);

		return result;
	}
}
