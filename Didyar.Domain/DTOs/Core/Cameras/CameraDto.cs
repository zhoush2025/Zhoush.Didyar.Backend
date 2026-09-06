using Didyar.Domain.DTOs.Core.CameraRegions;

namespace Didyar.Domain.DTOs.Core.Cameras;

public class CameraDto
{
	public Guid CameraId { get; set; }

	public string Name { get; set; }

	public string RTSP { get; set; }

	public string HTTP { get; set; }

	public int? Width { get; set; }

	public int? Height { get; set; }

	public string IP { get; set; }

	public int FPS { get; set; }

	public bool IsActive { get; set; }

	public List<CameraRegionDto> Regions { get; set; }
}
