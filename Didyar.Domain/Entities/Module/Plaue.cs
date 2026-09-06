using Didyar.Domain.Entities.Core;
using Didyar.Domain.Entities.Identity;
using Didyar.Domain.Entities.System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Didyar.Domain.Entities.Module;

public class Plaque : BaseEntity
{
	[Key]
	public Guid PlaqueId { get; set; }

	public Guid CameraId { get; set; }

	public Guid CameraRegionId { get; set; }

	public Guid? InputDirectionId { get; set; }

	public Guid? OutputDirectionId { get; set; }


	[ForeignKey(nameof(CameraId))]
	public required Camera Camera { get; set; }

	[ForeignKey(nameof(CameraRegionId))]
	public required CameraRegion CameraRegion { get; set; }

	[ForeignKey(nameof(InputDirectionId))]
	public BasicData? InputDirection { get; set; }

	[ForeignKey(nameof(OutputDirectionId))]
	public BasicData? OutputDirection { get; set; }
}
