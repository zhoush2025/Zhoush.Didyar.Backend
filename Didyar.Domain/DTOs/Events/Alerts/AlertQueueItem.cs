namespace Didyar.Domain.DTOs.Events.Alerts;

public class AlertQueueItem
{
	public PlaqueDetectionAlertQueueItem? PlaqueItem { get; set; }
	public FaceRecognitionAlertQueueItem? FaceItem { get; set; }
	public Guid CameraId { get; set; }
	public DateTime DetectionDate { get; set; }
	public string Image { get; set; }
	public dynamic Data { get; set; }
}


public class PlaqueDetectionAlertQueueItem
{
	public Guid PlaqueDetectionId { get; set; }
	public string P1 { get; set; }
	public string P2 { get; set; }
	public string P3 { get; set; }
	public string P4 { get; set; }
	public bool WithoutPlaque { get; set; }
	public int? VehicleCategory { get; set; }
}

public class FaceRecognitionAlertQueueItem
{
	public Guid FaceRecognitionId { get; set; }
	public Guid? PersonId { get; set; }
	public float? SimilarityConfidence { get; set; }
}