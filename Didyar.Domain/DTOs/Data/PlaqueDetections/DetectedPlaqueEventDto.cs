using Didyar.Domain.Enums;

namespace Didyar.Domain.DTOs.Data.PlaqueDetections;

public class DetectedPlaqueEventDto
{
	public Guid AlertId { get; set; }

	public AlertType AlertType { get; set; }

	public string? PhoneNumbers { get; set; }

	public string? BaleChatIds { get; set; }

	public string Contacts { get; set; }

	public string? NotificationTypes { get; set; }

	public int TrafficCount { get; set; }

	public int StayMinutes { get; set; }

	public string GateName { get; set; }

	public string AlertTitle { get; set; }

	public string? PersonIds { get; set; }

	public int? SmsTemplateId { get; set; }

	public string? SmsVariables { get; set; }

	public List<Guid> PersonsIdsList
	{
		get
		{
			try
			{
				return PersonIds?.Split(',').Select(x => Guid.Parse(x)).ToList() ?? new List<Guid>();
			}
			catch
			{
				return new List<Guid>();
			}
		}
	}
}
