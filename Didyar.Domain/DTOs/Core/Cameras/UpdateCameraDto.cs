namespace Didyar.Domain.DTOs.Core.Cameras;

public class UpdateCameraDto : InsertCameraDto
{
	public Guid CameraId { get; set; }
}
