using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.DTOs.Tozin.VehicleTypes;
using Didyar.Domain.Entities.Tozin;

namespace Didyar.Application.Repositories.Tozin;

public interface IVehicleTypeRepository : IBaseRepository<VehicleType>
{
	ValueTask<PaginationResponseDto<VehicleTypeListDto>> GetList(
		VehicleTypeListRequestDto model, Guid companyId);

	ValueTask<VehicleTypeDto> GetById(Guid vehicleTypeId, Guid companyId);

	ValueTask<List<VehicleTypeListDto>> GetVehicleTypes(Guid companyId);

	ValueTask<List<VehicleTypeItemListDto>> GetItemList(Guid companyId);
}