using Didyar.Domain.DTOs.Identity.RolePermissions;

namespace Didyar.Domain.DTOs.Identity.Roles;

public class RoleDto
{
	public Guid RoleId { get; set; }

	public string Title { get; set; }

	public List<RolePermissionDto> Permissions { get; set; }
}
