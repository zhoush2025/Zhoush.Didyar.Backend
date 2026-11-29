using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.Enums;

namespace Didyar.Domain.DTOs.Data.DetectionEvents;

public class GetDetectionEventListRequestDto : PaginationRequestDto
{
	public List<Guid> AlertIds { get; set; }
	public string FromDate { get; set; }
	public string ToDate { get; set; }
	public DetectionEventItemType? ItemType { get; set; }
}
