using Didyar.Domain.Enums;

namespace Didyar.Domain.Entities.Data;

public class DetectionEvent : BaseEntity
{
	public Guid DetectionEventId { get; set; }

	public Guid AlertId { get; set; }

	public DetectionEventItemType ItemType { get; set; }

	public Guid ItemId { get; set; }

	public DateTime DateTime { get; set; }

	public required string EventText { get; set; }

	public string Contacts { get; set; }

	public string AlertTitle { get; set; }
}
