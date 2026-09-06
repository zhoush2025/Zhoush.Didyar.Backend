using Didyar.Application.Services.Implementations;
using Didyar.Domain.DTOs.Data.PlaqueDetections;
using Didyar.Domain.DTOs.Events.Alerts;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.Entities.Data;

namespace Didyar.Application.Repositories.Data;

public interface IPlaqueDetectionRepository : IBaseRepository<PlaqueDetection>
{
	ValueTask<bool> CheckDuplicate(Guid cameraId, DateTime dateTime);
	ValueTask<PaginationResponseDto<PlaqueDetectionListDto>> GetList(PlaqueDetectionListRequestDto model, Guid companyId);
	ValueTask<List<PlaqueItemListDto>> GetItemList(PlaqueItemListRequestDto model, Guid companyId);
	ValueTask<List<PlaqueHistoryListDto>> GetPlaqueHistory(PlaqueHistoryListRequestDto model);
	ValueTask SendDetectedPlaqueEvents(AlertQueueItem model);
}
