using Didyar.Domain.DTOs.Identity.Persons;
using Didyar.Domain.DTOs.System.BasicDatas;
using Didyar.Domain.Enums;

namespace Didyar.Domain.DTOs.Core.Vehicles;

public class InsertVehicleDto
{
	public string P1 { get; set; }

	public string P2 { get; set; }

	public string P3 { get; set; }

	public string P4 { get; set; }

	public Guid? DriverId { get; set; }

	public InsertPersonDto? DriverInfo { get; set; }

	public Guid? VehicleTypeId { get; set; }

	public InsertBasicDataDto? VehicleTypeInfo { get; set; }

	public List<Guid> DepartmentIds { get; set; }
}
