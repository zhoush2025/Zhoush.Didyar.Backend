namespace Didyar.Domain.DTOs.Events.Alerts;

public class UpdateAlertDto : InsertAlertDto
{
	public Guid AlertId { get; set; }
}
