namespace Didyar.Domain.DTOs.Reports.Attendances;

public class GetPersonnelAttendanceResponseDto
{
	public string PersonnelCode { get; set; }

	public string FullName { get; set; }

	public string Shift { get; set; }

	public string? Entry1 { get; set; }
	public string? Exit1 { get; set; }

	public string? Entry2 { get; set; }
	public string? Exit2 { get; set; }

	public string? Entry3 { get; set; }
	public string? Exit3 { get; set; }

	public string? Entry4 { get; set; }
	public string? Exit4 { get; set; }

	public string? Entry5 { get; set; }
	public string? Exit5 { get; set; }

	public string? Entry6 { get; set; }
	public string? Exit6 { get; set; }

	public string DepartmanetName { get; set; }
}
