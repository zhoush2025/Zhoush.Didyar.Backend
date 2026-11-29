namespace Didyar.Domain.DTOs.Reports.FaceRecognition;

public class PersonnelMovementDto
{
	public Guid PersonId { get; set; }

	public string PersonName { get; set; }

	public Guid GateId { get; set; }

	public string GateName { get; set; }

	public string EventDate { get; set; } 

	public DateTime? EnterTime { get; set; }

	public DateTime? ExitTime { get; set; }

	public string? PersianEnterTime { get; set; }
	
	public string? PersianExitTime { get; set; }

	public string Status { get; set; }

	public int TotalAttendanceMinutes { get; set; }
}

public class GetPersonnelMovementResponseDto
{
	public Guid PersonId { get; set; }

	public string PersonName { get; set; }

	public List<GateMovementDto> Gates { get; set; }
}

public class GateMovementDto
{
	public Guid GateId { get; set; }

	public string GateName { get; set; }

	public List<DayMovementDto> Days { get; set; }
}

public class DayMovementDto
{
	public string Day { get; set; }

	public string TotalPresence { get; set; }

	public int TotalPresenceInMinutes { get; set; }

	public List<MovementDto> Movements { get; set; }
}

public class MovementDto
{
	public string EnterTime { get; set; }

	public string ExitTime { get; set; }
}
