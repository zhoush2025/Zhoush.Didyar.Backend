using Didyar.Domain.Entities.Core;
using Didyar.Domain.Entities.Identity;

namespace Didyar.Domain.Entities.System;

public class DepartmentVehicle
{
	public Guid DepartmentVehicleId { get; set; }

	public Guid DepartmentId { get; set; }

	public Guid VehicleId { get; set; }


	public virtual Department Department { get; set; }

	public virtual Vehicle Vehicle { get; set; }
}
