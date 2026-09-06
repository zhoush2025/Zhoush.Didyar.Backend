namespace Didyar.Domain.DTOs.Data.FireEvents;

public class InsertFireEventDto
{
	public Guid CameraId { get; set; }

	public string EventType { get; set; }

	public float Confidence { get; set; }

	public string DateTime { get; set; }

	public string Image { get; set; }
}
