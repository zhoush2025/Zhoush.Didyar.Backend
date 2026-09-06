using Didyar.Domain.Entities.Core;

namespace Didyar.Domain.Entities.System;

public class DepartmentGate
{
	public Guid DepartmentGateId { get; set; }

	public Guid DepartmentId { get; set; }

	public Guid GateId { get; set; }


	public virtual Department Department { get; set; }

	public virtual Gate Gate { get; set; }
}
