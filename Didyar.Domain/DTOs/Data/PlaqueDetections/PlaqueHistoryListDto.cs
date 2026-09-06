namespace Didyar.Domain.DTOs.Data.PlaqueDetections;

public class PlaqueHistoryListDto
{
	public string? EnterImageAddress { get; set; }

	public DateTime? EnterTime { get; set; }

	public string? EnterTimeFa { get; set; }

	public string? ExitImageAddress { get; set; }

	public DateTime? ExitTime { get; set; }

	public string? ExitTimeFa { get; set; }

	public int? StayMinutes { get; set; }
}
