namespace Didyar.Domain.DTOs.Data.PlaqueDetections;

public class PlaqueItemListDto
{
	public Guid? VehicleId { get; set; }

	public string P1 { get; set; }

	public string P2 { get; set; }

	public string P3 { get; set; }

	public string P4 { get; set; }

	public string PlaqueText
	{
		get
		{
			return P1 + P2 + P3 + P4;
		}
	}

	public int TrafficCount { get; set; }
}
