using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.DTOs.Tozin.Stations;
using Didyar.Domain.Entities.Tozin;

namespace Didyar.Application.Repositories.Tozin;

public interface IStationRepository : IBaseRepository<Station>
{
	ValueTask<PaginationResponseDto<StationListDto>> GetList(
		StationListRequestDto model, Guid companyId);

	ValueTask<StationDto> GetById(Guid stationId, Guid companyId);

	ValueTask<List<StationListDto>> GetStations(Guid companyId);

	ValueTask<List<ItemListDto>> GetItemList(Guid companyId);
}
