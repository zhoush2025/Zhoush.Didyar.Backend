using Didyar.Domain.Enums;

namespace Didyar.Domain.DTOs.Data.DetectionEvents;

public class GetDetectionEventListDto
{
	public Guid DetectionEventId { get; set; }
	public string AlertTitle { get; set; }
	public string Contacts { get; set; }
	public string EventText { get; set; }
	public DetectionEventItemType ItemType { get; set; }
	public string Thumbnail { get; set; }
	public string ImageAddress { get; set; }
	public string PersonName { get; set; }
	public string? P1 { get; set; }
	public string? P2 { get; set; }
	public string? P3 { get; set; }
	public string? P4 { get; set; }
	public string DateTime { get; set; }
	public int TotalCount { get; set; }
}
