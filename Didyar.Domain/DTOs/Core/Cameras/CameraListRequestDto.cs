using Didyar.Domain.DTOs.Shared;

namespace Didyar.Domain.DTOs.Core.Cameras;

public class CameraListRequestDto : PaginationRequestDto
{
	public string Filter { get; set; }
}
