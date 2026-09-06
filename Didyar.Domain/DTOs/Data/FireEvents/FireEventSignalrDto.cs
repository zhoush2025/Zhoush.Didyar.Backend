namespace Didyar.Domain.DTOs.Data.FireEvents;

public class FireEventSignalrDto
{
	public string CameraName { get; set; }

	public string EventType { get; set; }

	public float Confidence { get; set; }

	public string DateTime { get; set; }

	public string Image { get; set; }
}
