using Didyar.Application.ExtensionMethods;
using Didyar.Application.Repositories.Core;
using Didyar.Application.Repositories.Identitty;
using Didyar.Domain.DTOs.Core.Gates;
using Didyar.Domain.DTOs.Core.Vehicles;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.Entities.Core;
using Didyar.Infrastructure.Context;
using Didyar.Infrastructure.Helpers;
using Microsoft.EntityFrameworkCore;

namespace Didyar.Infrastructure.Implementations.Core;

public class VehicleRepository : BaseRepository<Vehicle>, IVehicleRepository
{
	private readonly DatabaseContext _context;
	private readonly IUserPermissionRepository _userPermissionRepository;
	public VehicleRepository(DatabaseContext context, IUserPermissionRepository userPermissionRepository) : base(context)
	{
		_context = context;
		_userPermissionRepository = userPermissionRepository;
	}

	public async ValueTask<VehicleDto> GetById(Guid vehicleId)
	{
		var result = await _context.Vehicles
			.Where(x => x.VehicleId == vehicleId)
			.Select(x => new VehicleDto()
			{
				VehicleId = x.VehicleId,
				DriverId = x.DriverId,
				P1 = x.P1,
				P2 = x.P2,
				P3 = x.P3,
				P4 = x.P4,
				VehicleTypeId = x.VehicleTypeId,
				DepartmentIds = x.Departments.Select(x => x.DepartmentId).ToList()
			}).FirstOrDefaultAsync();

		return result;
	}

	public async ValueTask<List<VehicleItemListDto>> GetItemList(Guid companyId, Guid userId)
	{
		var userPermissions = await _userPermissionRepository.GetAccessibleItemIds(Domain.Enums.UserPermissionItemType.Vehicle);

		var result = await _context.Vehicles
			.Where(x => x.CompanyId == companyId && (userPermissions.AccessToAll == true || userPermissions.ItemIds.Contains(x.VehicleId)))
			.Include(x => x.Driver)
			.Select(x => new VehicleItemListDto()
			{
				Id = x.VehicleId,
				Text = x.Driver.FirstName + " " + x.Driver.LastName + " " + x.P1 + x.P2 + x.P3 + x.P4,
				P1 = x.P1,
				P2 = x.P2,
				P3 = x.P3,
				P4 = x.P4,
				DriverName = x.Driver.FirstName + " " + x.Driver.LastName
			}).ToListAsync();

		return result;
	}

	public async ValueTask<PaginationResponseDto<VehicleListDto>> GetList(VehicleListRequestDto model, Guid companyId, Guid userId)
	{
		if (!string.IsNullOrEmpty(model.Filter))
			model.Filter = model.Filter.ToLower();

		var userPermissions = await _userPermissionRepository.GetAccessibleItemIds(Domain.Enums.UserPermissionItemType.Vehicle);

		var query = _context.Vehicles
						.Include(x => x.Driver)
						.Include(x => x.VehicleType)
						.Where(x => x.CompanyId == companyId &&
									(userPermissions.AccessToAll == true || userPermissions.ItemIds.Contains(x.VehicleId)) &&
									(string.IsNullOrEmpty(model.Filter) ||
									(x.P1 + x.P2 + x.P3 + x.P4).Contains(model.Filter) ||
									(x.Driver != null && ((x.Driver.FirstName + x.Driver.LastName).Contains(model.Filter)))
									))
						.Select(x => new VehicleListDto()
						{
							VehicleId = x.VehicleId,
							P1 = x.P1,
							P2 = x.P2,
							P3 = x.P3,
							P4 = x.P4,
							DriverName = x.Driver != null ? $"{x.Driver.FirstName} {x.Driver.LastName}" : "---",
							VehicleType = x.VehicleType != null ? x.VehicleType.Text : ""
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
