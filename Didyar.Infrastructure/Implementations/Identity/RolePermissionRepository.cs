using Didyar.Application.Repositories.Identitty;
using Didyar.Domain.Entities.Identity;
using Didyar.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Didyar.Infrastructure.Implementations.Identity;

public class RolePermissionRepository : BaseRepository<RolePermission>, IRolePermissionRepository
{
	private readonly DatabaseContext _context;
	public RolePermissionRepository(DatabaseContext context) : base(context)
	{
		_context = context;
	}

	public async ValueTask DeleteByRoleId(Guid roleId)
	{
		await _context.RolePermissions.Where(x => x.RoleId == roleId).ExecuteDeleteAsync();
	}
}
