using Didyar.Domain.DTOs.Core.Gates;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.DTOs.System.Groups;
using Didyar.Domain.Entities.System;

namespace Didyar.Application.Repositories.System;

public interface IGroupRepository : IBaseRepository<Group>
{
	ValueTask<List<GroupListDto>> GetList(GroupListRequestDto model, Guid companyId, Guid userId);

	ValueTask<List<ItemListDto>> GetItemList(Guid companyId, Guid userId);

	ValueTask<GroupDto> GetById(Guid groupId);
}
