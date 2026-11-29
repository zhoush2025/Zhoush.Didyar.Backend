using Didyar.Application.ExtensionMethods;
using Didyar.Application.Repositories.Data;
using Didyar.Domain.DTOs.Data.CameraLogs;
using Didyar.Domain.DTOs.Identity.Persons;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.Entities.Data;
using Didyar.Infrastructure.Context;
using Didyar.Infrastructure.Helpers;
using Microsoft.EntityFrameworkCore;

namespace Didyar.Infrastructure.Implementations.Core;

public class CameraLogRepository : BaseRepository<CameraLog>, ICameraLogRepository
{
	private readonly DatabaseContext _context;
	public CameraLogRepository(DatabaseContext context) : base(context)
	{
		_context = context;
	}

	public async ValueTask<PaginationResponseDto<CameraLogListDto>> GetList(CameraLogListRequestDto model, Guid companyId)
	{
		DateTime? fromDate = model.FromDate.ToGregorianDateTime();
		DateTime? toDate = model.ToDate.ToGregorianDateTime();

		var query = _context.CameraLogs
						.Include(x => x.Camera)
						.Where(x => x.IsDeleted == false && x.Camera.CompanyId == companyId &&
							(fromDate == null || x.DateTime >= fromDate) && 
							(toDate == null || x.DateTime <= toDate) &&
							(model.CameraIds.Count == 0 || model.CameraIds.Contains(x.CameraId))			
						)
						.OrderByDescending(x => x.DateTime)
						.Select(x => new CameraLogListDto()
						{
							CameraLogId = x.CameraLogId,
							CameraId = x.CameraId,
							CameraName = x.Camera.Name,
							DateTime = x.DateTime,
							Text = x.Text,
						})
						.AsQueryable();

		var paginationRequest = new PaginationRequestDto()
		{
			PageIndex = model.PageIndex,
			PageSize = model.PageSize,
		};

		var paginationResponse = await PaginationHelper.PaginateAsync(query, paginationRequest, CancellationToken.None);

		foreach (var item in paginationResponse.Data)
		{
			item.DateTimeFa = item.DateTime.ToPersian();
		}

		return paginationResponse;
	}
}
