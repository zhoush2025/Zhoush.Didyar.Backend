namespace Didyar.Domain.DTOs.Core.CameraRegions;

public class CameraRegionDto
{
	public Guid CameraRegionId { get; set; }

	public string Name { get; set; }

	public string Coordinates { get; set; }

	public string PictureSize { get; set; }
}
