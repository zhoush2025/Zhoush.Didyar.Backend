using Didyar.Domain.DTOs.Core.Vehicles;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.Entities.Core;

namespace Didyar.Application.Repositories.Core;

public interface IVehicleRepository : IBaseRepository<Vehicle>
{
	ValueTask<PaginationResponseDto<VehicleListDto>> GetList(VehicleListRequestDto model, Guid companyId, Guid userId);

	ValueTask<VehicleDto> GetById(Guid vehicleId);

	ValueTask<List<VehicleItemListDto>> GetItemList(Guid companyId, Guid userId);
}
