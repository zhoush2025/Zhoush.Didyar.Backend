using Didyar.Domain.DTOs.Shared;

namespace Didyar.Domain.DTOs.Data.PlaqueDetections;

public class PlaqueDetectionListRequestDto : PaginationRequestDto
{
	public string? P1 { get; set; }
	public string? P2 { get; set; }
	public string? P3 { get; set; }
	public string? P4 { get; set; }
	public string FromDate { get; set; }
	public string ToDate { get; set; }
	public List<Guid> GateIds { get; set; }
	public List<Guid> CameraIds { get; set; }
	public List<Guid> ProvinceIds { get; set; }
	public List<Guid> PlaqueTypeIds { get; set; }
	public List<Guid> VehicleIds { get; set; }
	public int? MaximumDifferenceCount { get; set; }
	public bool ShowPlaquesOnly { get; set; }
	public int? TrafficCount { get; set; }
	public bool ShowDeleted { get; set; } = false;
}
