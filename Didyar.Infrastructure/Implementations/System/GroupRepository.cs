using Didyar.Application.Repositories.Identitty;
using Didyar.Application.Repositories.System;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.DTOs.System.Groups;
using Didyar.Domain.Entities.System;
using Didyar.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Didyar.Infrastructure.Implementations.System;

public class GroupRepository : BaseRepository<Group>, IGroupRepository
{
	private readonly DatabaseContext _context;
	private readonly IUserPermissionRepository _userPermissionRepository;
	public GroupRepository(DatabaseContext context, IUserPermissionRepository userPermissionRepository) : base(context)
	{
		_context = context;
		_userPermissionRepository = userPermissionRepository;
	}

	public async ValueTask<GroupDto> GetById(Guid groupId)
	{
		var res = await _context
			.Groups
			.Where(g => g.GroupId == groupId )
			.Include(x => x.Items)
			.Select(x => new GroupDto()
			{
				GroupId = groupId,
				Name = x.Name,
				ManagerPersonId = x.ManagerPersonId,
				Items = x.Items.Select(y => new GroupItemDto()
				{
					ItemId = y.ItemId,
					ItemType = y.ItemType
				}).ToList()
			}).FirstOrDefaultAsync();

		return res;
	}

	public async ValueTask<List<ItemListDto>> GetItemList(Guid companyId, Guid userId)
	{
		var userPermissions = await _userPermissionRepository.GetAccessibleItemIds(Domain.Enums.UserPermissionItemType.Group);

		var res = await _context.Groups
			.Where(x => x.CompanyId == companyId && (userPermissions.AccessToAll == true || userPermissions.ItemIds.Contains(x.GroupId)))
			.OrderBy(x => x.ParentGroupId)
			.ThenBy(x => x.Name)
			.Select(x => new ItemListDto()
			{
				Id = x.GroupId,
				Text = x.Name,
			})
			.ToListAsync();

		return res;
	}

	public async ValueTask<List<GroupListDto>> GetList(GroupListRequestDto model, Guid companyId, Guid userId)
	{
		var userPermissions = await _userPermissionRepository.GetAccessibleItemIds(Domain.Enums.UserPermissionItemType.Group);

		var res = await _context.Groups
			.Where(x => (x.CompanyId == Guid.Empty || x.CompanyId == companyId) && (userPermissions.AccessToAll == true || userPermissions.ItemIds.Contains(x.GroupId)))
			.Select(x => new GroupListDto()
			{
				GroupId = x.GroupId,
				Name = x.Name,
				ParentGroupId = x.ParentGroupId
			}).ToListAsync();

		return res;
	}
}
