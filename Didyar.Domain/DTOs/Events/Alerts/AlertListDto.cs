using Didyar.Domain.Enums;

namespace Didyar.Domain.DTOs.Events.Alerts;

public class AlertListDto
{
	public Guid AlertId { get; set; }

	public string? Title { get; set; }

	public string? Description { get; set; }

	public string? PersonNames { get; set; }

	public string? NotificationTypes { get; set; }

	public List<AlertListDetailDto> Details { get; set; }
}

public class AlertListDetailDto
{
	public string ItemType { get; set; }

	public string Items { get; set; }

	public string GateNames { get; set; }

	public string AlertType { get; set; }
}