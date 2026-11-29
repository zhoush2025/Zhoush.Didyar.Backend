using Didyar.Domain.DTOs.Reports.FaceRecognition;

namespace Didyar.Domain.DTOs.Reports.PlaqueDetection;

public class PlaqueMovementDto
{
	public string? PlaqueText { get; set; }

	public string? P1 { get; set; }

	public string? P2 { get; set; }

	public string? P3 { get; set; }

	public string? P4 { get; set; }

	public string? PersonName { get; set; }

	public Guid GateId { get; set; }

	public string? GateName { get; set; }

	public string? EventDate { get; set; }

	public DateTime? EnterTime { get; set; }

	public DateTime? ExitTime { get; set; }

	public string? PersianEnterTime { get; set; }

	public string? PersianExitTime { get; set; }

	public string? Status { get; set; }

	public int TotalAttendanceMinutes { get; set; }
}

public class GetPlaqueMovementResponseDto
{
	public string? PlaqueText { get; set; }

	public string? P1 { get; set; }

	public string? P2 { get; set; }

	public string? P3 { get; set; }

	public string? P4 { get; set; }

	public string? PersonName { get; set; }

	public List<GateMovementDto> Gates { get; set; }
}
