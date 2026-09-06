using Didyar.Application.Repositories.Core;
using Didyar.Domain.DTOs.Core.CameraRegions;
using Didyar.Domain.DTOs.Core.Cameras;
using Didyar.Domain.DTOs.Identity.Persons;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.Entities.Core;
using Didyar.Domain.Entities.Identity;
using Didyar.Infrastructure.Context;
using Didyar.Infrastructure.Helpers;
using Microsoft.EntityFrameworkCore;

namespace Didyar.Infrastructure.Implementations.Core;

public class CameraRepository : BaseRepository<Camera>, ICameraRepository
{
	private readonly DatabaseContext _context;
	public CameraRepository(DatabaseContext context) : base(context)
	{
		_context = context;
	}

	public async ValueTask<CameraDto> GetById(Guid cameraId)
	{
		var result = await _context.Cameras
			.Where(x => x.CameraId == cameraId)
			.Select(x => new CameraDto()
			{
				CameraId = x.CameraId,
				Name = x.Name,
				RTSP = x.RTSP,
				HTTP = x.HTTP,
				FPS = x.FPS,
				IP = x.IP,
				Width = x.Width,
				Height = x.Height,
				IsActive = x.IsActive,
				Regions = x.Regions.Select(y => new CameraRegionDto()
				{
					CameraRegionId = y.CameraRegionId,
					Coordinates = y.Coordinates,
					PictureSize = y.PictureSize,
					Name = y.Name
				}).ToList()
			}).FirstOrDefaultAsync();

		return result;
	}

	public async ValueTask<List<CameraItemListDto>> GetItemList(Guid companyId)
	{
		var result = await _context.Cameras
			.Where(x => x.CompanyId == companyId)
			.Select(x => new CameraItemListDto()
			{
				Id = x.CameraId,
				Text = x.Name,
				RTSP = x.RTSP
			}).ToListAsync();

		return result;
	}

	public async ValueTask<List<CameraListDto>> GetCameras(Guid companyId)
	{
		var result = await _context.Cameras
			.Where(x => x.IsActive && x.CompanyId == companyId)
			.Select(x => new CameraListDto()
			{
				CameraId = x.CameraId,
				Name = x.Name,
				FPS = x.FPS,
				HTTP = x.HTTP,
				IP = x.IP,
				IsActive = x.IsActive,
				RTSP = x.RTSP
			}).ToListAsync();

		return result;
	}

	public async ValueTask<PaginationResponseDto<CameraListDto>> GetList(CameraListRequestDto model, Guid companyId)
	{
		if (!string.IsNullOrEmpty(model.Filter))
			model.Filter = model.Filter.ToLower();


		var query = _context.Cameras
						.Where(x => x.CompanyId == companyId &&
									(string.IsNullOrEmpty(model.Filter) ||
									x.Name.ToLower().Contains(model.Filter) ||
									x.HTTP.ToLower().Contains(model.Filter) ||
									x.IP.ToLower().Contains(model.Filter) ||
									x.RTSP.ToLower().Contains(model.Filter)))
						.Select(x => new CameraListDto()
						{
							CameraId = x.CameraId,
							RTSP = x.RTSP,
							Name = x.Name,
							IsActive = x.IsActive,
							IP = x.IP,
							HTTP = x.HTTP,
							FPS = x.FPS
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
