namespace Didyar.Domain.DTOs.Tozin.VehicleTypes;

public class UpdateVehicleTypeDto : InsertVehicleTypeDto
{
	public Guid VehicleTypeId { get; set; }
}
