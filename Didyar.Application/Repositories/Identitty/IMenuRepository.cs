using Didyar.Domain.DTOs.Identity.Menus;
using Didyar.Domain.Entities.Identity;

namespace Didyar.Application.Repositories.Identitty;

public interface IMenuRepository : IBaseRepository<Menu>
{
	ValueTask<List<MenuListDto>> GetList(MenuListRequestDto model);

	ValueTask<List<MenuWithActionListDto>> GetListWithAction(MenuListRequestDto model, Guid userId);

	ValueTask<MenuDto> GetById(Guid menuId);

	ValueTask<bool> HasChild(Guid menuId);
}
