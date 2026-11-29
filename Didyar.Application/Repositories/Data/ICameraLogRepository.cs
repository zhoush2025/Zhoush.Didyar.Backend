using Didyar.Domain.DTOs.Data.CameraLogs;
using Didyar.Domain.DTOs.Identity.Persons;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.Entities.Data;

namespace Didyar.Application.Repositories.Data;

public interface ICameraLogRepository : IBaseRepository<CameraLog>
{
	ValueTask<PaginationResponseDto<CameraLogListDto>> GetList(CameraLogListRequestDto model, Guid companyId);
}
