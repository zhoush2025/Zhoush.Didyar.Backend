using Didyar.Domain.Entities.Core;
using Didyar.Domain.Enums;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Didyar.Domain.Entities.Identity;

namespace Didyar.Domain.Entities.Data;

public class FaceRecognition : BaseEntity
{
	[Key]
	public Guid FaceRecognitionId { get; set; }

	public Guid CameraId { get; set; }

	public DirectionType DirectionType { get; set; }

	public DateTime DateTime { get; set; }

	public Guid? PersonId { get; set; }

	public float? SimilarityConfidence { get; set; }

	public string? Thumbnail { get; set; }

	public string ImageAddress { get; set; }

	public DateTime RegisterDateTime { get; set; }


	[ForeignKey(nameof(CameraId))]
	public Camera Camera { get; set; }

	[ForeignKey(nameof(PersonId))]
	public Person? Person { get; set; }
}
