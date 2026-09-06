namespace Didyar.Domain.DTOs.Data.PlaqueDetections;

public class PlaqueDetectionSignalrDto
{
	public string DateTime { get; set; }

	public string? P1 { get; set; }
	public string? P2 { get; set; }
	public string? P3 { get; set; }
	public string? P4 { get; set; }

	public Guid CameraId { get; set; }

	public string ImageAddress { get; set; }

	public string VehicleType { get; set; }
}
