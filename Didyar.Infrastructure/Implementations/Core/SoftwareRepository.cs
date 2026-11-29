using Didyar.Application.ExtensionMethods;
using Didyar.Application.Repositories.Core;
using Didyar.Domain.DTOs.Core.Gates;
using Didyar.Domain.DTOs.Core.Softwares;
using Didyar.Domain.DTOs.Events.Alerts;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.Entities.Core;
using Didyar.Infrastructure.Context;
using Didyar.Infrastructure.Helpers;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using Microsoft.EntityFrameworkCore;

namespace Didyar.Infrastructure.Implementations.Core;

public class SoftwareRepository : BaseRepository<Software>, ISoftwareRepository
{
	private readonly DatabaseContext _context;
	public SoftwareRepository(DatabaseContext context) : base(context)
	{
		_context = context;
	}

	public async ValueTask<SoftwareDto> GetById(Guid softwareId)
	{
		var result = await _context.Softwares
			.Where(x => x.SoftwareId == softwareId)
			.Select(x => new SoftwareDto()
			{
				SoftwareId = x.SoftwareId,
				Title = x.Title,
				Code = x.Code,
				PingInterval = x.PingInterval
			}).FirstOrDefaultAsync();

		return result;
	}

	public async ValueTask<List<ItemListDto>> GetItemList(Guid companyId)
	{
		var result = await _context.Softwares
			.Where(x => x.CompanyId == companyId)
			.Select(x => new ItemListDto()
			{
				Id = x.SoftwareId,
				Text = x.Title,
			}).ToListAsync();

		return result;
	}

	public async ValueTask<PaginationResponseDto<SoftwareListDto>> GetList(SoftwareListRequestDto model, Guid companyId)
	{
		var query = _context.Softwares
						.Where(x => x.CompanyId == companyId && 
							(string.IsNullOrEmpty(model.Filter) || x.Title.Contains(model.Filter) || x.Code.Contains(model.Filter))
						).AsQueryable();

		var paginationRequest = new PaginationRequestDto()
		{
			PageIndex = model.PageIndex,
			PageSize = model.PageSize,
		};

		var paginationResponse = await PaginationHelper.PaginateAsync(query, paginationRequest, CancellationToken.None);

		var data = paginationResponse.Data;

		var resultData = new List<SoftwareListDto>();

		foreach (var item in data)
		{
			var softwareListDto = new SoftwareListDto()
			{
				SoftwareId = item.SoftwareId,
				Code = item.Code,
				Title = item.Title,
				LastPingDateTime = item.LastPingDateTime,
				LastPointDateTimeFa = item.LastPingDateTime != null ? item.LastPingDateTime!.ToPersian() : "---",
				PingInterval = item.PingInterval
			};

			resultData.Add(softwareListDto);
		}

		var res = new PaginationResponseDto<SoftwareListDto>
		{
			Data = resultData,
			TotalCount = paginationResponse.TotalCount,
			TotalPageCount = paginationResponse.TotalPageCount
		};

		return res;
	}
}
