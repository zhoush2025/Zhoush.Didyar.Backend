using Didyar.Application.Repositories.Tozin;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.DTOs.Tozin.Stations;
using Didyar.Domain.Entities.Tozin;
using Didyar.Infrastructure.Context;
using Didyar.Infrastructure.Helpers;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Didyar.Infrastructure.Implementations.Tozin;

public class StationRepository : BaseRepository<Station>, IStationRepository
{
	private readonly DatabaseContext _context;

	public StationRepository(DatabaseContext context) : base(context)
	{
		_context = context;
	}

	public async ValueTask<StationDto> GetById(Guid stationId, Guid companyId)
	{
		var result = await _context.Stations
			.Where(x => x.StationId == stationId &&
						x.CompanyId == companyId)
			.Select(x => new StationDto
			{
				StationId = x.StationId,
				Name = x.Name,
				CameraRTSP = x.CameraRTSP,
				Description = x.Description,
				COM = x.COM,
				BaudRate = x.BaudRate,
				DataBits = x.DataBits
			})
			.FirstOrDefaultAsync();

		return result;
	}

	public async ValueTask<List<ItemListDto>> GetItemList(Guid companyId)
	{
		var result = await _context.Stations
			.Where(x => x.CompanyId == companyId)
			.Select(x => new ItemListDto
			{
				Id = x.StationId,
				Text = x.Name
			})
			.ToListAsync();

		return result;
	}

	public async ValueTask<List<StationListDto>> GetStations(Guid companyId)
	{
		var result = await _context.Stations
			.Where(x => x.CompanyId == companyId)
			.Select(x => new StationListDto
			{
				StationId = x.StationId,
				Name = x.Name,
				CameraRTSP = x.CameraRTSP,
				Description = x.Description,
				COM = x.COM,
				BaudRate = x.BaudRate,
				DataBits = x.DataBits
			})
			.ToListAsync();

		return result;
	}

	public async ValueTask<PaginationResponseDto<StationListDto>> GetList(
		StationListRequestDto model, Guid companyId)
	{
		if (!string.IsNullOrEmpty(model.Filter))
			model.Filter = model.Filter.ToLower();

		var query = _context.Stations
			.Where(x =>
				x.CompanyId == companyId &&
				(string.IsNullOrEmpty(model.Filter) ||
				 x.Name.ToLower().Contains(model.Filter) ||
				 x.CameraRTSP.ToLower().Contains(model.Filter) ||
				 x.COM.ToLower().Contains(model.Filter) ||
				 x.Description.ToLower().Contains(model.Filter)))
			.Select(x => new StationListDto
			{
				StationId = x.StationId,
				Name = x.Name,
				CameraRTSP = x.CameraRTSP,
				Description = x.Description,
				COM = x.COM,
				BaudRate = x.BaudRate,
				DataBits = x.DataBits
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
