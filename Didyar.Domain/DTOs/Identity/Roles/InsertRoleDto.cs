using Didyar.Domain.DTOs.Identity.RolePermissions;

namespace Didyar.Domain.DTOs.Identity.Roles;

public class InsertRoleDto
{
	public string Title { get; set; }

	public List<RolePermissionDto> Permissions { get; set; }

	public bool IsPublic { get; set; } = false;
}
