using Didyar.Application.ExtensionMethods;
using Didyar.Application.Repositories.Identitty;
using Didyar.Domain.DTOs.Identity.MenuActions;
using Didyar.Domain.Entities.Identity;
using Didyar.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Didyar.Infrastructure.Implementations.Identity;

public class MenuActionRepository : BaseRepository<MenuAction>, IMenuActionRepository
{
	private readonly DatabaseContext _context;
	public MenuActionRepository(DatabaseContext context) : base(context)
	{
		_context = context;
	}

	public async ValueTask<List<MenuActionListDto>> GetList(MenuActionListRequestDto model)
	{
		var result = await _context.MenuActions
			.Where(x => x.MenuId == model.MenuId)
			.Select(x => new MenuActionListDto()
			{
				ActionType = x.ActionType,
				ActionTypeValue = x.ActionType.ToDisplayName(),
				MenuActionId = x.MenuActionId
			}).ToListAsync();

		return result;
	}
}
