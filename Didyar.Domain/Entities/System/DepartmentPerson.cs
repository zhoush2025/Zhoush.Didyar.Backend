using Didyar.Domain.Entities.Core;
using Didyar.Domain.Entities.Identity;

namespace Didyar.Domain.Entities.System;

public class DepartmentPerson
{
	public Guid DepartmentPersonId { get; set; }

	public Guid DepartmentId { get; set; }

	public Guid PersonId { get; set; }


	public virtual Department Department { get; set; }

	public virtual Person Person { get; set; }
}
