namespace Didyar.Domain.DTOs.Data.Monitoing;

public class GetMonitoringGateListDto
{
	public Guid GateId { get; set; }

	public string Name { get; set; }

	public List<GetMonitoringCameraListDto> Cameras { get; set; }
}

public class GetMonitoringCameraListDto
{
	public Guid CameraId { get; set; }

	public string HttpLink { get; set; }

	public string Name { get; set; }
}
