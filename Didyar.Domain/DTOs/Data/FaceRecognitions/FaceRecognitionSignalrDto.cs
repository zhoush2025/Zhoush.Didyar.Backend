namespace Didyar.Domain.DTOs.Data.FaceRecognitions;

public class FaceRecognitionSignalrDto
{
	public string DateTime { get; set; }

	public Guid? PersonId { get; set; }

	public Guid CameraId { get; set; }

	public string ImageAddress { get; set; }

	public float? SimilarityConfidence { get; set; }
}
