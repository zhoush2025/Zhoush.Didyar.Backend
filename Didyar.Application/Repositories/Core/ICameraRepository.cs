using Didyar.Domain.DTOs.Core.Cameras;
using Didyar.Domain.DTOs.Identity.Persons;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.Entities.Core;

namespace Didyar.Application.Repositories.Core;

public interface ICameraRepository : IBaseRepository<Camera>
{
	ValueTask<PaginationResponseDto<CameraListDto>> GetList(CameraListRequestDto model, Guid companyId);
	ValueTask<CameraDto> GetById(Guid cameraId);
	ValueTask<List<CameraListDto>> GetCameras(Guid companyId);
	ValueTask<List<CameraItemListDto>> GetItemList(Guid companyId);
}
