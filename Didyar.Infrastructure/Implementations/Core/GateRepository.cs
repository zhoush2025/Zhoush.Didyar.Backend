using Didyar.Application.Repositories.Core;
using Didyar.Domain.DTOs.Core.Cameras;
using Didyar.Domain.DTOs.Core.Gates;
using Didyar.Domain.DTOs.Data.Monitoing;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.Entities.Core;
using Didyar.Infrastructure.Context;
using Didyar.Infrastructure.Helpers;
using Microsoft.EntityFrameworkCore;

namespace Didyar.Infrastructure.Implementations.Core;

public class GateRepository : BaseRepository<Gate>, IGateRepository
{
	private readonly DatabaseContext _context;
	public GateRepository(DatabaseContext context) : base(context)
	{
		_context = context;
	}

	public async ValueTask<PaginationResponseDto<GateListDto>> GetList(GateListRequestDto model, Guid companyId)
	{
		if (!string.IsNullOrEmpty(model.Filter))
			model.Filter = model.Filter.ToLower();


		var query = _context.Gates
						.Where(x => x.CompanyId == companyId &&
									(string.IsNullOrEmpty(model.Filter) ||
									x.Name.ToLower().Contains(model.Filter) ||
									x.Description.ToLower().Contains(model.Filter)))
						.Select(x => new GateListDto()
						{
							GateId = x.GateId,
							Name = x.Name,
							Description = x.Description,
							InputCameras = x.InputCameras.Select(x => x.Name).ToList(),
							OutputCameras = x.OutputCameras.Select(x => x.Name).ToList(),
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

	public async ValueTask<GateDto> GetById(Guid gateId)
	{
		var result = await _context.Gates
			.Where(x => x.GateId == gateId)
			.Select(x => new GateDto()
			{
				GateId = x.GateId,
				Name = x.Name,
				Description = x.Description,
				InputCameras = x.InputCameras.Select(x => x.CameraId).ToList(),
				OutputCameras = x.OutputCameras.Select(x => x.CameraId).ToList()
			}).FirstOrDefaultAsync();

		return result;
	}

	public async ValueTask<List<ItemListDto>> GetItemList(Guid companyId)
	{
		var result = await _context.Gates
			.Where(x => x.CompanyId == companyId)
			.Select(x => new ItemListDto()
			{
				Id = x.GateId,
				Text = x.Name,
			}).ToListAsync();

		return result;
	}

	public void AttachRange(ICollection<Camera> cameras)
	{
		try
		{
			_context.AttachRange(cameras);
		}
		catch { }
	}

	public async ValueTask<List<GetMonitoringGateListDto>> GetMonitoringGateLists(Guid companyId)
	{
		var gates = await _context.Gates
			.Where(x => x.CompanyId == companyId)
			.Select(x => new
			{
				x.GateId,
				x.Name,

				InputCameras = x.InputCameras
					.Select(y => new GetMonitoringCameraListDto
					{
						CameraId = y.CameraId,
						Name = y.Name,
						HttpLink = y.HTTP
					}),

				OutputCameras = x.OutputCameras
					.Select(y => new GetMonitoringCameraListDto
					{
						CameraId = y.CameraId,
						Name = y.Name,
						HttpLink = y.HTTP
					})
			})
			.ToListAsync();

		var res = gates.Select(x => new GetMonitoringGateListDto
				{
					GateId = x.GateId,
					Name = x.Name,
					Cameras = x.InputCameras
						.Concat(x.OutputCameras)
						.DistinctBy(x => x.CameraId)
						.ToList()
				}).ToList();

		return res;
	}
}
