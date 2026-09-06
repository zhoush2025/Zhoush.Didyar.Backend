using Didyar.Domain.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Didyar.Domain.Entities.Identity;

public class RolePermission
{
	public Guid RolePermissionId { get; set; }

	public Guid RoleId { get; set; }

	public Guid ItemId { get; set; }

	public RolePermissionItemType ItemType { get; set; }


	[ForeignKey(nameof(RoleId))]
	public virtual Role Role { get; set; }
}
