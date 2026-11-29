using Didyar.Domain.Entities.Core;
using System.ComponentModel.DataAnnotations.Schema;

namespace Didyar.Domain.Entities.Data;

public class CameraLog : BaseEntity
{
	public Guid CameraLogId { get; set; }

	public required Guid CameraId { get; set; }

	public required string Text { get; set; }

	public DateTime DateTime { get; set; }

	[ForeignKey(nameof(CameraId))]
	public virtual Camera Camera { get; set; }
}
