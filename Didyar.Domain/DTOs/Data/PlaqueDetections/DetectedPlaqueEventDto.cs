using Didyar.Domain.Enums;

namespace Didyar.Domain.DTOs.Data.PlaqueDetections;

public class DetectedPlaqueEventDto
{
	public AlertType AlertType { get; set; }

	public string? PhoneNumbers { get; set; }

	public string Contacts { get; set; }

	public string? NotificationTypes { get; set; }

	public int TrafficCount { get; set; }

	public int StayMinutes { get; set; }

	public string GateName { get; set; }

	public string AlertTitle { get; set; }
}
