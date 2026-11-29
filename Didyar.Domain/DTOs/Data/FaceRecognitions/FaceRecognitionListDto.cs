namespace Didyar.Domain.DTOs.Data.FaceRecognitions;

public class FaceRecognitionListDto
{
	public Guid FaceRecognitionId { get; set; }

	public Guid? PersonId { get; set; }

	public string CameraName { get; set; }

	public string GateName { get; set; }

	public string DateTime { get; set; }

	public string? PersonFullName { get; set; }

	public float? SimilarityConfidence { get; set; }

	public string? Thumbnail { get; set; }

	public string ImageAddress { get; set; }

	public bool IsUnknown { get; set; }

	public bool IsDeleted { get; set; }

	public int TotalCount { get; set; }
}
