using Didyar.Domain.Enums;

namespace Didyar.Domain.DTOs.Data.FaceRecognitions;

public class InsertFaceRecognitionDto
{
	public int SqliteId { get; set; }

	public Guid CameraId { get; set; }

	public DirectionType DirectionType { get; set; }

	public DateTime DateTime { get; set; }

	public Guid? PersonId { get; set; }

	public float? SimilarityConfidence { get; set; }

	public string Image { get; set; }
}
