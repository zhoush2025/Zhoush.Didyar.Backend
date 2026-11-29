using Didyar.Domain.Enums;

namespace Didyar.Domain.DTOs.Data.PlaqueDetections;

public class PlaqueDetectionListDto
{
	public Guid PlaqueDetectionId { get; set; }

	public string CameraName { get; set; }

	public string GateName { get; set; }

	public string DateTime { get; set; }

	public string? P1 { get; set; }

	public string? P2 { get; set; }

	public string? P3 { get; set; }

	public string? P4 { get; set; }

	public string? PlaqueText { get; set; }

	public float? VehicleConfidence { get; set; }

	public VehicleType? VehicleType { get; set; }

	public string? VehicleTypeStr { get; set; }

	public string? Thumbnail { get; set; }

	public string ImageAddress { get; set; }

	public string? PlaqueImage { get; set; }

	public int TrafficCount { get; set; }

	public string ProvinceName { get; set; }

	public string? DriverName { get; set; }

	public bool IsDeleted { get; set; }

	public int TotalCount { get; set; }
}
