namespace Didyar.Domain.DTOs.Data.TrackPersons;

public class TrackPersonReportDto
{
	public string PersonFullName { get; set; }

	public string CameraName { get; set; }

	public float? Confidence { get; set; }

	public string DetectionArea { get; set; }

	public string Type { get; set; }

	public string Image { get; set; }

	public string DateTime { get; set; }
}
