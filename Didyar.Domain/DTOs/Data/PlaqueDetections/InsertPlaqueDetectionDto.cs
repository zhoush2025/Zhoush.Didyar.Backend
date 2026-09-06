using Didyar.Domain.Enums;

namespace Didyar.Domain.DTOs.Data.PlaqueDetections;

public class InsertPlaqueDetectionDto
{
	public int SqliteId { get; set; }

	public Guid CameraId { get; set; }

	public DateTime DetectionDate { get; set; }

	public string? PlaqueString { get; set; }

	public string Image { get; set; }

	public string? PlaqueImage { get; set; }

	public string? VehicleType { get; set; }

	public VehicleType? VehicleTypeEnum =>
				int.TryParse(VehicleType, out var value) &&
				Enum.IsDefined(typeof(VehicleType), value)
					? (VehicleType)value
					: null;
}
