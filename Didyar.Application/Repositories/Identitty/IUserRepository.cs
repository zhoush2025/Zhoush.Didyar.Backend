using Didyar.Domain.DTOs.Identity.Roles;
using Didyar.Domain.DTOs.Identity.Users;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.Enums;

namespace Didyar.Application.Repositories.Identitty;

public interface IUserRepository
{
	ValueTask<PaginationResponseDto<UserListDto>> GetList(UserListRequestDto model, Guid companyId, Guid userId);
	ValueTask<UserDto> GetById(Guid userId, Guid companyId);
	ValueTask<InfoUserDto> GetUserInfo(Guid userId);
	ValueTask<IEnumerable<UserPermissionDto>> GetUserPermissions(Guid userId, PlatformType platform);
}
