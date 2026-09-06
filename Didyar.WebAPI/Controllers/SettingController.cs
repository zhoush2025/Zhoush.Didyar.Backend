using Didyar.Application.Repositories.Identitty;
using Didyar.Domain.DTOs.Identity.Setting;
using Didyar.Domain.DTOs.Shared;
using Didyar.Infrastructure.Implementations.Identity;
using Didyar.WebAPI.Attributes;
using Didyar.WebAPI.Utils;
using Microsoft.AspNetCore.Mvc;

namespace Didyar.WebAPI.Controllers;

[Route("[controller]")]
[ApiController]
[JwtAuthorize]
public class SettingController : ControllerBase
{
	private readonly ISettingRepository _settingRepository;

	public SettingController(ISettingRepository settingRepository)
	{
		_settingRepository = settingRepository;
	}

	[HttpGet("[action]/{key}")]
	public async Task<SettingDto> GetByKey(string key)
	{
		Guid companyId = HttpContext.GetCompanyId();

		var res = await _settingRepository.GetSettingByKey(key);

		return res;
	}
}
