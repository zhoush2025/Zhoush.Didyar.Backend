using Didyar.Application.Constants;
using Didyar.Application.ExtensionMethods;
using Didyar.Application.Repositories.Identitty;
using Didyar.Domain.DTOs.Identity.Menus;
using Didyar.Domain.DTOs.Identity.Persons;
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
public class MenuController : ControllerBase
{
	private readonly IMenuRepository _menuRepository;

	public MenuController(IMenuRepository menuRepository)
	{
		_menuRepository = menuRepository;
	}

	[HttpPost("[action]")]
	public async ValueTask<List<MenuListDto>> Get(MenuListRequestDto model)
	{
		var result = await _menuRepository.GetList(model);

		return result;
	}

	[HttpPost("[action]")]
	public async ValueTask<List<MenuWithActionListDto>> GetWithAction(MenuListRequestDto model)
	{
		Guid userId = HttpContext.GetUserId();

		var result = await _menuRepository.GetListWithAction(model, userId);

		return result;
	}

	[HttpPost("[action]/{menuId}")]
	public async ValueTask<MenuDto> Get(Guid menuId)
	{
		var result = await _menuRepository.GetById(menuId);

		return result;
	}

	[HttpPost("[action]")]
	public async ValueTask<Guid> Create([FromBody] InsertMenuDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		Menu menu = new Menu()
		{
			Title = model.Title,
			ParentMenuId = model.ParentMenuId,
			Link = model.Link,
			Icon = model.Icon,
			PlatformType = model.PlatformType,
			ViewOrder = model.ViewOrder
		};

		await _menuRepository.AddAsync(menu, CancellationToken.None);

		return menu.MenuId;
	}

	[HttpPost("[action]")]
	public async ValueTask<Guid> Update([FromBody] UpdateMenuDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		Menu? menu = await _menuRepository.GetByIdAsync(CancellationToken.None, model.MenuId);

		if (menu == null)
		{
			throw new AppException("منو با این مشخصات یافت نشد", ResponseStatusCode.NotFound.ToValue());
		}

		menu.Title = model.Title;
		menu.Link = model.Link;
		menu.Icon = model.Icon;
		menu.ViewOrder = model.ViewOrder;

		await _menuRepository.UpdateAsync(menu, CancellationToken.None);

		return menu.MenuId;
	}

	[HttpDelete("[action]/{id}")]
	public async ValueTask<bool> Delete(Guid id)
	{
		var menu = await _menuRepository.GetByIdAsync(CancellationToken.None, id);
		if (menu == null)
			throw new AppException(ResponseStatusCode.NotFound.ToDisplayName(), ResponseStatusCode.NotFound.ToValue());

		bool hasChild = await _menuRepository.HasChild(id);
		if (hasChild)
			throw new AppException("امکان حذف منو به دلیل وابستگی منوهای زیر مجموعه وجود ندارد", ResponseStatusCode.BadRequest.ToValue());

		await _menuRepository.DeleteAsync(menu, CancellationToken.None);

		return true;
	}
}
