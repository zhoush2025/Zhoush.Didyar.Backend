using Didyar.Domain.Entities.Identity;
using Didyar.Domain.Entities.Shared;
using Didyar.Domain.Enums;

namespace Didyar.Application.Repositories.Identitty;

public interface IUserPermissionRepository : IBaseRepository<UserPermission>
{
	ValueTask<AccessibleItemsResult> GetAccessibleItemIds(UserPermissionItemType itemType);
}
