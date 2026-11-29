using Didyar.Domain.DTOs.Shared;

namespace Didyar.Domain.DTOs.Data.CameraLogs;

public class CameraLogListRequestDto : PaginationRequestDto
{
	public string FromDate { get; set; }
	public string ToDate { get; set; }
	public List<Guid> CameraIds { get; set; }
}
