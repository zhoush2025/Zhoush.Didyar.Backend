using Didyar.Application.Repositories.System;
using Didyar.Domain.DTOs.Core.CameraRegions;
using Didyar.Domain.DTOs.Core.Cameras;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.DTOs.System.Shifts;
using Didyar.Domain.Entities.System;
using Didyar.Infrastructure.Context;
using Didyar.Infrastructure.Helpers;
using Microsoft.EntityFrameworkCore;

namespace Didyar.Infrastructure.Implementations.System;

public class ShiftRepository : BaseRepository<Shift>, IShiftRepository
{
	private readonly DatabaseContext _context;
	public ShiftRepository(DatabaseContext context) : base(context)
	{
		_context = context;
	}

	public async ValueTask<ShiftDto> GetById(Guid shiftId)
	{
		var result = await _context.Shifts
			.Where(x => x.ShiftId == shiftId)
			.Select(x => new ShiftDto()
			{
				ShiftId = x.ShiftId,
				Name = x.Name,
				Schedules = x.Schedules.Select(x => new ShiftScheduleDto()
				{
					DayIndex = x.DayIndex,
					FromHour = x.FromHour,
					ToHour = x.ToHour,
				}).ToList()
			}).FirstOrDefaultAsync();

		return result;
	}

	public async ValueTask<List<ItemListDto>> GetItemList(Guid companyId)
	{
		var result = await _context.Shifts
			.Where(x => x.CompanyId == companyId)
			.Select(x => new ItemListDto()
			{
				Id = x.ShiftId,
				Text = x.Name,
			}).ToListAsync();

		return result;
	}

	public async ValueTask<PaginationResponseDto<ShiftListDto>> GetList(ShiftListRequestDto model, Guid companyId)
	{
		if (!string.IsNullOrEmpty(model.Filter))
			model.Filter = model.Filter.ToLower();


		var query = _context.Shifts
						.Where(x => x.CompanyId == companyId &&
									(string.IsNullOrEmpty(model.Filter) ||
									x.Name.ToLower().Contains(model.Filter)))
						.Select(x => new ShiftListDto()
						{
							ShiftId = x.ShiftId,
							Name = x.Name
						})
						.AsQueryable();

		var paginationRequest = new PaginationRequestDto()
		{
			PageIndex = model.PageIndex,
			PageSize = model.PageSize,
		};

		var paginationResponse = await PaginationHelper.PaginateAsync(query, paginationRequest, CancellationToken.None);

		return paginationResponse;
	}
}
