using Didyar.Domain.Enums;

namespace Didyar.Domain.DTOs.Reports.PlaqueDetection;

public class GetPlaqueMovementRequestDto
{
	public string? P1 { get; set; }
	public string? P2 { get; set; }
	public string? P3 { get; set; }
	public string? P4 { get; set; }

	public string FromDate { get; set; }

	public string ToDate { get; set; }

	public List<Guid> GateIds { get; set; }

	public List<Guid> ShiftIds { get; set; }

	public List<Guid> DepartmentIds { get; set; }

	public List<Guid> VehicleIds { get; set; }

	public int? MaximumDifferenceCount { get; set; }

	public int PageIndex { get; set; }

	public int PageSize { get; set; }

	public bool FilterAttendanceTime { get; set; }

	public FilterAttendanceOperator? FilterAttendanceOperator { get; set; }

	public int? FilterAttendanceMinutes { get; set; }

	public bool RemoveGap { get; set; }

	public int? GapMinutes { get; set; }
}
