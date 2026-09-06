using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Didyar.Domain.Entities.Core;

public class CameraRegion : BaseEntity
{
	[Key]
	public Guid CameraRegionId { get; set; }

	public Guid CameraId { get; set; }

	public required string Name { get; set; }

	public required string Coordinates { get; set; }

	public required string PictureSize { get; set; }


	[ForeignKey(nameof(CameraId))]
	public virtual Camera Camera { get; set; }
}
