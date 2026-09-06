using Didyar.Application.Constants;
using Didyar.Application.ExtensionMethods;
using Didyar.Application.Repositories.System;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.DTOs.System.BasicDatas;
using Didyar.Domain.Entities.System;
using Didyar.Domain.Enums;
using Didyar.WebAPI.Attributes;
using Didyar.WebAPI.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Didyar.WebAPI.Controllers;

[Route("[controller]")]
[ApiController]
[JwtAuthorize]
public class BasicDataController : ControllerBase
{
	private readonly IBasicDataRepository _basicDataRepository;

	public BasicDataController(IBasicDataRepository basicDataRepository)
	{
		_basicDataRepository = basicDataRepository;
	}

	[HttpPost("[action]")]
	public async ValueTask<PaginationResponseDto<BasicDataListDto>> Get(BasicDataListRequestDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		var result = await _basicDataRepository.GetList(model, companyId);

		return result;
	}

	[HttpGet("[action]/{basicDataId}")]
	public async ValueTask<BasicDataDto> Get(Guid basicDataId)
	{
		var result = await _basicDataRepository.GetById(basicDataId);

		return result;
	}

	[HttpGet("[action]/{grouKey}")]
	[AllowAnonymous]
	public async ValueTask<List<ItemListDto>> GetItemList(string grouKey)
	{
		var result = await _basicDataRepository.GetItemList(grouKey);

		return result;
	}

	[HttpPost("[action]")]
	public async ValueTask<Guid> Create([FromBody] InsertBasicDataDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();
		Guid basicDataTypeId = await _basicDataRepository.GetBasicDataTypeId(model.GroupKey);

		BasicData BasicData = new BasicData()
		{
			Text = model.Text,
			Code = model.Code,
			BasicDataTypeId = basicDataTypeId,
			CompanyId = model.IsPublic ? null : companyId
		};

		await _basicDataRepository.AddAsync(BasicData, CancellationToken.None);

		return BasicData.BasicDataId;
	}

	[HttpPost("[action]")]
	public async ValueTask<Guid> Update([FromBody] UpdateBasicDataDto model)
	{
		BasicData? basicData = await _basicDataRepository.GetByIdAsync(CancellationToken.None, model.BasicDataId);

		if (basicData == null)
		{
			throw new AppException("تعاریف پایه با این مشخصات یافت نشد", ResponseStatusCode.NotFound.ToValue());
		}

		basicData.Text = model.Text;
		basicData.Code = model.Code;

		await _basicDataRepository.UpdateAsync(basicData, CancellationToken.None);

		return basicData.BasicDataId;
	}

	[HttpDelete("[action]/{id}")]
	public async ValueTask<bool> Delete(Guid id)
	{
		var basicData = await _basicDataRepository.GetByIdAsync(CancellationToken.None, id);
		if (basicData == null)
			throw new AppException(ResponseStatusCode.NotFound.ToDisplayName(), ResponseStatusCode.NotFound.ToValue());

		await _basicDataRepository.DeleteAsync(basicData, CancellationToken.None);

		return true;
	}
}
