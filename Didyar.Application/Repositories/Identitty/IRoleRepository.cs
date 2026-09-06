using Didyar.Domain.DTOs.Identity.Persons;
using Didyar.Domain.DTOs.Identity.Roles;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.Entities.Identity;

namespace Didyar.Application.Repositories.Identitty;

public interface IRoleRepository : IBaseRepository<Role>
{
	ValueTask<PaginationResponseDto<RoleListDto>> GetList(RoleListRequestDto model, Guid companyId, Guid userId);
	ValueTask<RoleDto> GetById(Guid roleId);
	ValueTask<List<ItemListDto>> GetItemList(Guid companyId, Guid userId);
	ValueTask<bool> CheckExists(string name, Guid companyId, Guid? roleId);
}
