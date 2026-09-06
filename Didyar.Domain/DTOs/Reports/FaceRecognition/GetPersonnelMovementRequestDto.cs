using Didyar.Domain.Enums;

namespace Didyar.Domain.DTOs.Reports.FaceRecognition;

public class GetPersonnelMovementRequestDto
{
	public string FromDate { get; set; }

	public string ToDate { get; set; }

	public List<Guid> PersonIds { get; set; }

	public List<Guid> GateIds { get; set; }

	public List<Guid> ShiftIds { get; set; }

	public List<Guid> DepartmentIds { get; set; }

	public int PageIndex { get; set; }

	public int PageSize { get; set; }

	public int? FaceRecognitionConfidence { get; set; }

	public bool FilterAttendanceTime { get; set; }

	public FilterAttendanceOperator? FilterAttendanceOperator { get; set; }

	public int? FilterAttendanceMinutes { get; set; }

	public bool RemoveGap { get; set; }

	public int? GapMinutes { get; set; }
}
