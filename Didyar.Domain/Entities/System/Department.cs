using Didyar.Domain.Entities.Identity;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Didyar.Domain.Entities.System;

public class Department : BaseEntity
{
	[Key]
	public Guid DepartmentId { get; set; }

	public required string Name { get; set; }

	public Guid? ManagerPersonId { get; set; }

	public Guid? ParentId { get; set; }

	public Guid CompanyId { get; set; }


	[ForeignKey(nameof(ManagerPersonId))]
	public virtual Person? Manager { get; set; }


	public virtual ICollection<DepartmentGate> Gates { get; set; }

	public virtual ICollection<DepartmentPerson> Persons { get; set; }

	public virtual ICollection<DepartmentVehicle> Vehicles { get; set; }
}
