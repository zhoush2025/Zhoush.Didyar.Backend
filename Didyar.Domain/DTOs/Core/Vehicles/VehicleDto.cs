using Didyar.Domain.Enums;

namespace Didyar.Domain.DTOs.Core.Vehicles;

public class VehicleDto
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

	public Guid? DriverId { get; set; }

	public Guid? VehicleTypeId { get; set; }

	public List<Guid> DepartmentIds { get; set; }
}
