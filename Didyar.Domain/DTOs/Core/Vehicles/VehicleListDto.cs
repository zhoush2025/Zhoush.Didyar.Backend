namespace Didyar.Domain.DTOs.Core.Vehicles;

public class VehicleListDto
{
	public Guid VehicleId { get; set; }

	public string P1 { get; set; }

	public string P2 { get; set; }

	public string P3 { get; set; }

	public string P4 { get; set; }

	public string Plaque
	{
		get
		{
			return P1 + P2 + P3 + P4;
		}
	}

	public string? DriverName { get; set; }

	public string? VehicleType { get; set; }
}
