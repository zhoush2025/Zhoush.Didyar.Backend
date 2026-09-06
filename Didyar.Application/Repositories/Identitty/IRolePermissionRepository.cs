using Didyar.Domain.Entities.Identity;

namespace Didyar.Application.Repositories.Identitty;

public interface IRolePermissionRepository : IBaseRepository<RolePermission>
{
	ValueTask DeleteByRoleId(Guid roleId);
}
