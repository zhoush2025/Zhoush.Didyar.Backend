using Didyar.Domain.Entities.Identity;
using Didyar.Domain.Entities.System;
using Didyar.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Didyar.Domain.Entities.Core;

public class Vehicle : BaseEntity
{
	[Key]
	public Guid VehicleId { get; set; }

	public Guid CompanyId { get; set; }

	public string P1 { get; set; }

	public string P2 { get; set; }

	public string P3 { get; set; }

	public string P4 { get; set; }

	public Guid? DriverId { get; set; }

	public Guid? VehicleTypeId { get; set; }


	[ForeignKey(nameof(DriverId))]
	public virtual Person? Driver { get; set; }

	[ForeignKey(nameof(VehicleTypeId))]
	public virtual BasicData? VehicleType { get; set; }

	public virtual List<DepartmentVehicle> Departments { get; set; }
}
