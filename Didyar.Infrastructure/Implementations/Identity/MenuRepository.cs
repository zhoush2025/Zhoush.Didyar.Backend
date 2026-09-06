using Azure.Core;
using Didyar.Application.ExtensionMethods;
using Didyar.Application.Repositories.Identitty;
using Didyar.Domain.DTOs.Identity.Menus;
using Didyar.Domain.Entities.Identity;
using Didyar.Domain.Enums;
using Didyar.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Didyar.Infrastructure.Implementations.Identity;

public class MenuRepository : BaseRepository<Menu>, IMenuRepository
{
	private readonly DatabaseContext _context;
	private readonly IUserRepository _userRepository;
	public MenuRepository(DatabaseContext context, IUserRepository userRepository) : base(context)
	{
		_context = context;
		_userRepository = userRepository;
	}

	public async ValueTask<MenuDto> GetById(Guid menuId)
	{
		var result = await _context.Menus
			.Where(x => x.MenuId == menuId)
			.Select(x => new MenuDto()
			{
				MenuId = x.MenuId,
				Title = x.Title,
				Icon = x.Icon,
				Link = x.Link,
				ParentMenuId = x.ParentMenuId,
				PlatformType = x.PlatformType,
				ViewOrder = x.ViewOrder
			}).FirstOrDefaultAsync();

		return result;
	}

	public async ValueTask<List<MenuListDto>> GetList(MenuListRequestDto model)
	{
		var result = await _context.Menus
			.Where(x => x.PlatformType == model.Platform)
			.OrderBy(x => x.ParentMenuId)
			.ThenBy(x => x.ViewOrder)
			.Select(x => new MenuListDto()
			{
				MenuId = x.MenuId,
				ParentMenuId = x.ParentMenuId,
				Title = x.Title
			}).ToListAsync();

		return result;
	}

	public async ValueTask<List<MenuWithActionListDto>> GetListWithAction(MenuListRequestDto model, Guid userId)
	{
		var userPermissions = await _userRepository.GetUserPermissions(userId, model.Platform);

		var result = new List<MenuWithActionListDto>();

		var menus = await _context.Menus
			.Where(x => x.PlatformType == model.Platform)
			.OrderBy(x => x.ParentMenuId)
			.ThenBy(x => x.ViewOrder)
			.ToListAsync();

		result.AddRange(menus.Where(x => userPermissions.Any(y => y.MenuId == x.MenuId)).Select(x => new MenuWithActionListDto()
		{
			MenuId = x.MenuId,
			ParentMenuId = x.ParentMenuId,
			Title = x.Title,
			ItemType = RolePermissionItemType.Menu
		}));

		var actions = await _context.MenuActions
			.Include(x => x.Menu)
			.Where(x => x.Menu.PlatformType == model.Platform)
			.OrderBy(x => x.MenuId)
			.ToListAsync();

		result.AddRange(actions.Where(x => userPermissions.Any(y => y.MenuId == x.MenuId) &&
				userPermissions.FirstOrDefault(y => x.MenuId == y.MenuId)!.Actions.Contains(x.ActionType))
				.Select(x => new MenuWithActionListDto()
				{
					MenuId = x.MenuActionId,
					ParentMenuId = x.MenuId,
					Title = x.ActionType.ToDisplayName(),
					ItemType = RolePermissionItemType.MenuAction
				}).ToList());

		return result;
	}

	public async ValueTask<bool> HasChild(Guid menuId)
	{
		var result = await _context.Menus.AnyAsync(x => x.ParentMenuId == menuId);

		return result;
	}
}
