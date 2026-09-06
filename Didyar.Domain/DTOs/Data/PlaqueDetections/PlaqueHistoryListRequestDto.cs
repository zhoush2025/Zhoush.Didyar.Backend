namespace Didyar.Domain.DTOs.Data.PlaqueDetections;

public class PlaqueHistoryListRequestDto
{
	public required string FromDate { get; set; }

	public required string ToDate { get; set; }

	public required string P1 { get; set; }

	public required string P2 { get; set; }

	public required string P3 { get; set; }

	public required string P4 { get; set; }
}
