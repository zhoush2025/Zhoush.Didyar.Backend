namespace Didyar.Domain.DTOs.Core.Cameras;

public class CameraListDto
{
	public Guid CameraId { get; set; }

	public string Name { get; set; }

	public string RTSP { get; set; }

	public string HTTP { get; set; }

	public string IP { get; set; }

	public int FPS { get; set; }

	public bool IsActive { get; set; }
}
