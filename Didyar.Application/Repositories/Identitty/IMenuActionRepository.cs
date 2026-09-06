using Didyar.Domain.DTOs.Identity.MenuActions;
using Didyar.Domain.Entities.Identity;

namespace Didyar.Application.Repositories.Identitty;

public interface IMenuActionRepository : IBaseRepository<MenuAction>
{
	ValueTask<List<MenuActionListDto>> GetList(MenuActionListRequestDto model);
}
