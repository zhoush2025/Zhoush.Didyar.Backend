using Didyar.Domain.Enums;

namespace Didyar.Domain.DTOs.Reports.Attendances;

public class GetPersonnelAttendanceRequestDto
{
	public string Date { get; set; }

	public List<Guid>? PersonIds { get; set; }

	public List<Guid>? GateIds { get; set; }

	public List<Guid>? ShiftIds { get; set; }

	public List<Guid>? DepartmentIds { get; set; }

	public PersonnelSortType SortType { get; set; } = PersonnelSortType.PersonnelCode;

	public SortDirection SortDirection { get; set; } = SortDirection.Ascending;

	public int? FaceRecognitionConfidence { get; set; }

	public bool? RemoveGap { get; set; }

	public int? GapMinutes { get; set; }
}