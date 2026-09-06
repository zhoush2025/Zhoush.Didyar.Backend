namespace Didyar.Domain.DTOs.Core.Vehicles;

public class UpdateVehicleDto : InsertVehicleDto
{
	public Guid VehicleId { get; set; }
}
