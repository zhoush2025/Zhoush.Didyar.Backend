using Didyar.Application.Constants;
using Didyar.Application.ExtensionMethods;
using Didyar.Application.Repositories.Core;
using Didyar.Domain.DTOs.Core.Softwares;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.Entities.Core;
using Didyar.Domain.Enums;
using Didyar.WebAPI.Attributes;
using Didyar.WebAPI.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Didyar.WebAPI.Controllers;

[Route("[controller]")]
[ApiController]
[JwtAuthorize]
public class SoftwareController : ControllerBase
{
	private readonly ISoftwareRepository _softwareRepository;

	public SoftwareController(ISoftwareRepository softwareRepository)
	{
		_softwareRepository = softwareRepository;
	}

	[HttpPost("[action]")]
	public async ValueTask<PaginationResponseDto<SoftwareListDto>> Get(SoftwareListRequestDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		var result = await _softwareRepository.GetList(model, companyId);

		return result;
	}

	[HttpPost("[action]/{softwareId}")]
	public async ValueTask<SoftwareDto> Get(Guid softwareId)
	{
		var result = await _softwareRepository.GetById(softwareId);

		return result;
	}

	[HttpPost("[action]")]
	public async Task<List<ItemListDto>> GetItemList()
	{
		Guid companyId = HttpContext.GetCompanyId();

		var res = await _softwareRepository.GetItemList(companyId);

		return res;
	}

	[HttpPost("[action]")]
	public async ValueTask<Guid> Create([FromBody] InsertSoftwareDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		var software = new Software
		{
			Title = model.Title,
			Code = model.Code,
			LastPingDateTime = null,
			CompanyId = companyId,
			PingInterval = model.PingInterval,
		};

		await _softwareRepository.AddAsync(software, CancellationToken.None);
		return software.SoftwareId;
	}

	[HttpPost("[action]")]
	public async ValueTask<Guid> Update([FromBody] UpdateSoftwareDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		Software? software = await _softwareRepository.Entities
			.FirstOrDefaultAsync(x => x.SoftwareId == model.SoftwareId);

		if (software == null)
		{
			throw new AppException("نرم افزار با این مشخصات یافت نشد", ResponseStatusCode.NotFound.ToValue());
		}

		software.Title = model.Title;
		software.Code = model.Code;
		software.PingInterval = model.PingInterval;

		await _softwareRepository.UpdateAsync(software, CancellationToken.None, clearChangeTracker: false);

		return software.SoftwareId;
	}

	[HttpDelete("[action]/{id}")]
	public async ValueTask<bool> Delete(Guid id)
	{
		var software = await _softwareRepository.GetByIdAsync(CancellationToken.None, id);
		if (software == null)
			throw new AppException(ResponseStatusCode.NotFound.ToDisplayName(), ResponseStatusCode.NotFound.ToValue());

		await _softwareRepository.DeleteAsync(software, CancellationToken.None);

		return true;
	}

	[HttpPost("[action]/{code}")]
	[AllowAnonymous]
	public async ValueTask<bool> Ping(string code)
	{
		var software = await _softwareRepository.Entities
			.FirstOrDefaultAsync(x => x.Code == code);

		if (software == null)
			throw new AppException(
				"نرم افزار با این مشخصات یافت نشد",
				ResponseStatusCode.NotFound.ToValue()
			);

		software.LastPingDateTime = DateTime.Now;
		software.IsOfflineAlertSent = false;

		await _softwareRepository.UpdateAsync(
			software,
			CancellationToken.None,
			clearChangeTracker: false
		);

		return true;
	}
}
