using Didyar.Domain.DTOs.Shared;

namespace Didyar.Domain.DTOs.Data.PlaqueDetections;

public class PlaqueDetectionListRequestDto : PaginationRequestDto
{
	public string? P1 { get; set; }
	public string? P2 { get; set; }
	public string? P3 { get; set; }
	public string? P4 { get; set; }
	public DateTime FromDate { get; set; }
	public DateTime ToDate { get; set; }
	public List<Guid>? GateIds { get; set; }
	public List<Guid>? CameraIds { get; set; }
	public List<Guid>? ProvinceIds { get; set; }
	public List<Guid>? PlaqueTypeIds { get; set; }
	public List<Guid>? VehicleIds { get; set; }
	public List<Guid>? DepartmentIds { get; set; }
	public List<int>? VehicleCategoryIds { get; set; }
	public int? MaximumDifferenceCount { get; set; }
	public int? PlaqueFilter { get; set; }
	public int? TrafficCount { get; set; }
	public bool ShowDeleted { get; set; } = false;
}
