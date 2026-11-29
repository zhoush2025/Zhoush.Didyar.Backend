using Didyar.Application.Constants;
using Didyar.Application.ExtensionMethods;
using Didyar.Application.Repositories.System;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.DTOs.System.SmsTemplates;
using Didyar.Domain.Entities.System;
using Didyar.Domain.Enums;
using Didyar.WebAPI.Attributes;
using Didyar.WebAPI.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Didyar.WebAPI.Controllers;

[Route("[controller]")]
[ApiController]
[JwtAuthorize]
public class SmsTemplateController : ControllerBase
{
	private readonly ISmsTemplateRepository _smsTemplateRepository;

	public SmsTemplateController(ISmsTemplateRepository smsTemplateRepository)
	{
		_smsTemplateRepository = smsTemplateRepository;
	}

	[HttpPost("[action]")]
	public async ValueTask<PaginationResponseDto<SmsTemplateListDto>> Get(
		SmsTemplateListRequestDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		var result = await _smsTemplateRepository.GetList(model, companyId);

		return result;
	}

	[HttpPost("[action]/{smsTemplateId}")]
	public async ValueTask<SmsTemplateDto> Get(Guid smsTemplateId)
	{
		Guid companyId = HttpContext.GetCompanyId();

		var result = await _smsTemplateRepository.GetById(smsTemplateId, companyId);

		if (result == null)
			throw new AppException(
				"قالب پیامکی با این مشخصات یافت نشد",
				ResponseStatusCode.NotFound.ToValue());

		return result;
	}

	[HttpPost("[action]")]
	public async Task<List<ItemListDto>> GetItemList()
	{
		Guid companyId = HttpContext.GetCompanyId();

		var result = await _smsTemplateRepository.GetItemList(companyId);

		return result;
	}

	[HttpPost("[action]")]
	public async Task<List<SmsTemplateVariableDto>> GetVariables()
	{
		var result = await _smsTemplateRepository.GetVariables();

		return result;
	}

	[HttpPost("[action]")]
	public async ValueTask<Guid> Create([FromBody] InsertSmsTemplateDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		await ValidateVariables(model.VariableIds);

		var smsTemplate = new SmsTemplate
		{
			Title = model.Title,
			TemplateId = model.TemplateId,
			Website = model.Website,
			MessageBody = model.MessageBody,
			CompanyId = companyId,

			Parameters = model.VariableIds
				.Distinct()
				.Select(id => new SmsTemplateParameter
				{
					SmsSystemVariableId = id
				})
				.ToList()
		};

		await _smsTemplateRepository.AddAsync(
			smsTemplate,
			CancellationToken.None);

		return smsTemplate.SmsTemplateId;
	}

	[HttpPost("[action]")]
	public async ValueTask<Guid> Update([FromBody] UpdateSmsTemplateDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		await ValidateVariables(model.VariableIds);

		var smsTemplate = await _smsTemplateRepository.Entities
			.Include(x => x.Parameters)
			.FirstOrDefaultAsync(x =>
				x.SmsTemplateId == model.SmsTemplateId &&
				x.CompanyId == companyId);

		if (smsTemplate == null)
		{
			throw new AppException(
				"قالب پیامکی با این مشخصات یافت نشد",
				ResponseStatusCode.NotFound.ToValue());
		}

		smsTemplate.Title = model.Title;
		smsTemplate.TemplateId = model.TemplateId;
		smsTemplate.Website = model.Website;
		smsTemplate.MessageBody = model.MessageBody;

		smsTemplate.Parameters.Clear();

		foreach (var variableId in model.VariableIds.Distinct())
		{
			smsTemplate.Parameters.Add(new SmsTemplateParameter
			{
				SmsTemplateId = smsTemplate.SmsTemplateId,
				SmsSystemVariableId = variableId
			});
		}

		await _smsTemplateRepository.UpdateAsync(
			smsTemplate,
			CancellationToken.None);

		return smsTemplate.SmsTemplateId;
	}

	[HttpDelete("[action]/{id}")]
	public async ValueTask<bool> Delete(Guid id)
	{
		Guid companyId = HttpContext.GetCompanyId();

		var smsTemplate = await _smsTemplateRepository.Entities
			.FirstOrDefaultAsync(x =>
				x.SmsTemplateId == id &&
				x.CompanyId == companyId);

		if (smsTemplate == null)
		{
			throw new AppException(
				ResponseStatusCode.NotFound.ToDisplayName(),
				ResponseStatusCode.NotFound.ToValue());
		}

		await _smsTemplateRepository.DeleteAsync(
			smsTemplate,
			CancellationToken.None);

		return true;
	}

	private async Task ValidateVariables(List<Guid> variableIds)
	{
		var variables = await _smsTemplateRepository.GetVariables();

		var validIds = variables
			.Select(x => x.SmsSystemVariableId)
			.ToHashSet();

		var invalidIds = variableIds
			.Distinct()
			.Where(id => !validIds.Contains(id))
			.ToList();

		if (invalidIds.Any())
		{
			throw new AppException(
				"یک یا چند متغیر انتخاب‌شده معتبر نیستند",
				ResponseStatusCode.BadRequest.ToValue());
		}
	}
}