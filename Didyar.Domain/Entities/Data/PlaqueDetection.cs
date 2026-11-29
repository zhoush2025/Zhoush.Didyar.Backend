using Didyar.Domain.Entities.Core;
using Didyar.Domain.Entities.Identity;
using Didyar.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Didyar.Domain.Entities.Data;

public class PlaqueDetection : BaseEntity
{
	[Key]
	public Guid PlaqueDetectionId { get; set; }

	public Guid CameraId { get; set; }

	public DirectionType DirectionType { get; set; }

	public DateTime DateTime { get; set; }

	public string? P1 { get; set; }

	public string? P2 { get; set; }

	public string? P3 { get; set; }

	public string? P4 { get; set; }

	public string? PlaqueText { get; set; }

	public float? VehicleConfidence { get; set; }

	public VehicleType? VehicleType { get; set; }

	public string? Thumbnail { get; set; }

	public string ImageAddress { get; set; }

	public string PlaqueImage { get; set; }

	public DateTime RegisterDateTime { get; set; }


	[ForeignKey(nameof(CameraId))]
	public Camera Camera { get; set; }
}
