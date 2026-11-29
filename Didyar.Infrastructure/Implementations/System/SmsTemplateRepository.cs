using Didyar.Application.Repositories.System;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.DTOs.System.SmsTemplates;
using Didyar.Domain.Entities.System;
using Didyar.Infrastructure.Context;
using Didyar.Infrastructure.Helpers;
using Microsoft.EntityFrameworkCore;

namespace Didyar.Infrastructure.Implementations.System;

public class SmsTemplateRepository : BaseRepository<SmsTemplate>, ISmsTemplateRepository
{
	private readonly DatabaseContext _context;

	public SmsTemplateRepository(DatabaseContext context) : base(context)
	{
		_context = context;
	}

	public async ValueTask<SmsTemplateDto?> GetById(
		Guid smsTemplateId,
		Guid companyId)
	{
		var result = await _context.SmsTemplates
			.Where(x => x.SmsTemplateId == smsTemplateId &&
						x.CompanyId == companyId)
			.Select(x => new SmsTemplateDto
			{
				SmsTemplateId = x.SmsTemplateId,
				Title = x.Title,
				TemplateId = x.TemplateId,
				Website = x.Website,
				MessageBody = x.MessageBody,

				VariableIds = x.Parameters
					.Select(p => p.SmsSystemVariableId)
					.ToList(),

				Variables = x.Parameters
					.Select(p => new SmsTemplateVariableDto
					{
						SmsSystemVariableId = p.SmsSystemVariable.SmsSystemVariableId,
						VariableName = p.SmsSystemVariable.VariableName,
						DisplayName = p.SmsSystemVariable.DisplayName,
						Description = p.SmsSystemVariable.Description
					}).ToList()
			})
			.FirstOrDefaultAsync();

		return result;
	}

	public async ValueTask<List<ItemListDto>> GetItemList(Guid companyId)
	{
		var result = await _context.SmsTemplates
			.Where(x => x.CompanyId == companyId)
			.Select(x => new ItemListDto
			{
				Id = x.SmsTemplateId,
				Text = x.Title
			})
			.ToListAsync();

		return result;
	}

	public async ValueTask<List<SmsTemplateVariableDto>> GetVariables()
	{
		var result = await _context.SmsSystemVariables
			.OrderBy(x => x.DisplayName)
			.Select(x => new SmsTemplateVariableDto
			{
				SmsSystemVariableId = x.SmsSystemVariableId,
				VariableName = x.VariableName,
				DisplayName = x.DisplayName,
				Description = x.Description
			})
			.ToListAsync();

		return result;
	}

	public async ValueTask<PaginationResponseDto<SmsTemplateListDto>> GetList(
		SmsTemplateListRequestDto model,
		Guid companyId)
	{
		if (!string.IsNullOrEmpty(model.Filter))
			model.Filter = model.Filter.ToLower();

		var query = _context.SmsTemplates
			.Where(x => x.CompanyId == companyId &&
						(string.IsNullOrEmpty(model.Filter) ||
						 x.Title.ToLower().Contains(model.Filter) ||
						 x.TemplateId.ToString().Contains(model.Filter)))
			.Select(x => new SmsTemplateListDto
			{
				SmsTemplateId = x.SmsTemplateId,
				Title = x.Title,
				TemplateId = x.TemplateId,
				Website = x.Website,
				VariableCount = x.Parameters.Count()
			})
			.AsQueryable();

		var paginationRequest = new PaginationRequestDto
		{
			PageIndex = model.PageIndex,
			PageSize = model.PageSize
		};

		var paginationResponse = await PaginationHelper.PaginateAsync(
			query,
			paginationRequest,
			CancellationToken.None);

		return paginationResponse;
	}
}