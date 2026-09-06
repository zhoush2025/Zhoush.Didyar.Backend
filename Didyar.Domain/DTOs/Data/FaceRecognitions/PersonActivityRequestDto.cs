namespace Didyar.Domain.DTOs.Data.FaceRecognitions;

public class PersonActivityRequestDto
{
	public Guid PersonId { get; set; }
	public string FromDate { get; set; }
	public string ToDate { get; set; }
	public int? FaceRecognitionConfidence { get; set; }
}
