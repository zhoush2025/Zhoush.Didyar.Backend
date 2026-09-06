using Didyar.Application.Repositories.System;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.DTOs.System.BasicDatas;
using Didyar.Domain.Entities.System;
using Didyar.Infrastructure.Context;
using Didyar.Infrastructure.Helpers;
using Microsoft.EntityFrameworkCore;

namespace Didyar.Infrastructure.Implementations.System;

public class BasicDataRepository : BaseRepository<BasicData>, IBasicDataRepository
{
	private readonly DatabaseContext _context;
	public BasicDataRepository(DatabaseContext context) : base(context)
	{
		_context = context;
	}

	public async ValueTask<Guid> GetBasicDataTypeId(string groupKey)
	{
		var res = await _context.BasicDataTypes.FirstOrDefaultAsync(x => x.Code == groupKey);

		return res?.BasicDataTypeId ?? Guid.Empty;
	}

	public async ValueTask<BasicDataDto> GetById(Guid basicDataId)
	{
		var result = await _context.BasicDatas
			.Where(x => x.BasicDataId == basicDataId && x.IsDeleted == false)
			.Include(x => x.BasicDataType)
			.Select(x => new BasicDataDto()
			{
				BasicDataId = x.BasicDataId,
				GroupKey = x.BasicDataType.Code,
				Code = x.Code,
				Text = x.Text,
				IsPublic = x.CompanyId == null
			}).FirstOrDefaultAsync();

		return result;
	}

	public async ValueTask<List<ItemListDto>> GetItemList(string groupKey)
	{
		var result = await _context.BasicDatas
			.Include(x => x.BasicDataType)
			.Where(x => x.IsDeleted == false && x.BasicDataType.Code == groupKey)
			.Select(x => new ItemListDto()
			{
				Id = x.BasicDataId,
				Text = x.Text
			}).ToListAsync();

		return result;
	}

	public async ValueTask<PaginationResponseDto<BasicDataListDto>> GetList(BasicDataListRequestDto model, Guid companyId)
	{
		var query = _context.BasicDatas
			.Include(x => x.BasicDataType)
			.Where(x => (x.CompanyId == null || x.CompanyId == companyId)
			&& (string.IsNullOrEmpty(model.Filter) || x.Text.Contains(model.Filter))
			&& x.IsDeleted == false && x.BasicDataType.Code == model.GroupKey)
			.OrderByDescending(x => x.InsertDateTime)
			.Select(x => new BasicDataListDto()
			{
				BasicDataId = x.BasicDataId,
				Code = x.Code,
				Text = x.Text,
				Editable = x.CompanyId != null
			}).AsQueryable();

		var paginationRequest = new PaginationRequestDto()
		{
			PageIndex = model.PageIndex,
			PageSize = model.PageSize,
		};

		var paginationResponse = await PaginationHelper.PaginateAsync(query, paginationRequest, CancellationToken.None);

		return paginationResponse;
	}
}
