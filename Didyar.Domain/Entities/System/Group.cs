using Didyar.Domain.Entities.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Didyar.Domain.Entities.System;

public class Group : BaseEntity
{
	[Key]
	public Guid GroupId { get; set; }

	public required string Name { get; set; }

	public Guid? ManagerPersonId { get; set; }

	public Guid? ParentGroupId { get; set; }

	public Guid CompanyId { get; set; }


	[ForeignKey(nameof(ManagerPersonId))]
	public virtual Person? Manager {  get; set; }

	public virtual List<GroupItem> Items { get; set; }
}
