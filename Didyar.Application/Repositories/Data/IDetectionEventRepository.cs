using Didyar.Domain.DTOs.Data.DetectionEvents;
using Didyar.Domain.DTOs.Data.FaceRecognitions;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.Entities.Data;

namespace Didyar.Application.Repositories.Data;

public interface IDetectionEventRepository : IBaseRepository<DetectionEvent>
{
	ValueTask<PaginationResponseDto<GetDetectionEventListDto>> GetList(GetDetectionEventListRequestDto model, Guid companyId, Guid userId);
}
