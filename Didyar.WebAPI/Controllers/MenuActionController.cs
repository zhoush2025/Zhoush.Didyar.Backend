using Didyar.Application.Constants;
using Didyar.Application.ExtensionMethods;
using Didyar.Application.Repositories.Identitty;
using Didyar.Domain.DTOs.Identity.MenuActions;
using Didyar.Domain.DTOs.Identity.Menus;
using Didyar.Domain.Entities.Identity;
using Didyar.Domain.Enums;
using Didyar.Infrastructure.Implementations.Identity;
using Didyar.WebAPI.Attributes;
using Didyar.WebAPI.Utils;
using Microsoft.AspNetCore.Mvc;

namespace Didyar.WebAPI.Controllers;

[Route("[controller]")]
[ApiController]
[JwtAuthorize]
public class MenuActionController : ControllerBase
{
	private readonly IMenuActionRepository _menuActionRepository;

	public MenuActionController(IMenuActionRepository menuActionRepository)
	{
		_menuActionRepository = menuActionRepository;
	}

	[HttpPost("[action]")]
	public async ValueTask<List<MenuActionListDto>> Get(MenuActionListRequestDto model)
	{
		var result = await _menuActionRepository.GetList(model);

		return result;
	}

	[HttpPost("[action]")]
	public async ValueTask<Guid> Create([FromBody] InsertMenuActionDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		MenuAction menuAction = new MenuAction()
		{
			ActionType = model.ActionType,
			MenuId = model.MenuId
		};

		await _menuActionRepository.AddAsync(menuAction, CancellationToken.None);

		return menuAction.MenuActionId;
	}

	[HttpDelete("[action]/{id}")]
	public async ValueTask<bool> Delete(Guid id)
	{
		var menuAction = await _menuActionRepository.GetByIdAsync(CancellationToken.None, id);
		if (menuAction == null)
			throw new AppException(ResponseStatusCode.NotFound.ToDisplayName(), ResponseStatusCode.NotFound.ToValue());

		await _menuActionRepository.DeleteAsync(menuAction, CancellationToken.None);

		return true;
	}
}
