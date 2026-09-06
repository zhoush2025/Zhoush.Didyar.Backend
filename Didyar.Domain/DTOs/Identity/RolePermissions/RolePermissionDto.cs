using Didyar.Domain.Enums;

namespace Didyar.Domain.DTOs.Identity.RolePermissions;

public class RolePermissionDto
{
	public Guid RolePermissionId { get; set; }

	public Guid ItemId { get; set; }

	public RolePermissionItemType ItemType { get; set; }
}
