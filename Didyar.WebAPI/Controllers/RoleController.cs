using Didyar.Application.Constants;
using Didyar.Application.ExtensionMethods;
using Didyar.Application.Repositories.Identitty;
using Didyar.Domain.DTOs.Identity.Roles;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.Entities.Identity;
using Didyar.Domain.Enums;
using Didyar.WebAPI.Attributes;
using Didyar.WebAPI.Utils;
using Microsoft.AspNetCore.Mvc;

namespace Didyar.WebAPI.Controllers;

[Route("[controller]")]
[ApiController]
[JwtAuthorize]
public class RoleController : ControllerBase
{
	private readonly IRoleRepository _roleRepository;
	private readonly IRolePermissionRepository _rolePermissionRepository;

	public RoleController(IRoleRepository roleRepository, IRolePermissionRepository rolePermissionRepository)
	{
		_roleRepository = roleRepository;
		_rolePermissionRepository = rolePermissionRepository;
	}

	[HttpPost("[action]")]
	public async ValueTask<PaginationResponseDto<RoleListDto>> Get(RoleListRequestDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();
		Guid userId = HttpContext.GetUserId();

		var result = await _roleRepository.GetList(model, companyId, userId);

		return result;
	}

	[HttpPost("[action]/{roleId}")]
	public async ValueTask<RoleDto> Get(Guid roleId)
	{
		var result = await _roleRepository.GetById(roleId);

		return result;
	}

	[HttpPost("[action]")]
	public async ValueTask<List<ItemListDto>> GetItemList()
	{
		Guid companyId = HttpContext.GetCompanyId();
		Guid userId = HttpContext.GetUserId();

		var result = await _roleRepository.GetItemList(companyId, userId);

		return result;
	}

	[HttpPost("[action]")]
	public async ValueTask<Guid> Create([FromBody] InsertRoleDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		bool isExists = await _roleRepository.CheckExists(model.Title, companyId, null);
		if (isExists)
			throw new AppException("عنوان وارد شده قبلا در سیستم ثبت شده است");

		Role role = new Role()
		{
			Name = model.Title,
			NormalizedName = model.Title.ToUpper(),
			CompanyId = model.IsPublic ? Guid.Empty : companyId,
		};

		await _roleRepository.AddAsync(role, CancellationToken.None);

		List<RolePermission> permissions = model.Permissions.Select(x => new RolePermission()
		{
			ItemId = x.ItemId,
			ItemType = x.ItemType,
			RoleId = role.Id
		}).ToList();

		await _rolePermissionRepository.AddRangeAsync(permissions, CancellationToken.None);

		return role.Id;
	}

	[HttpPost("[action]")]
	public async ValueTask<Guid> Update([FromBody] UpdateRoleDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		Role? role = await _roleRepository.GetByIdAsync(CancellationToken.None, model.RoleId);

		if (role == null)
		{
			throw new AppException("نقش با این مشخصات یافت نشد", ResponseStatusCode.NotFound.ToValue());
		}

		bool isExists = await _roleRepository.CheckExists(model.Title, companyId, role.Id);
		if (isExists)
			throw new AppException("عنوان وارد شده قبلا در سیستم ثبت شده است");

		role.Name = model.Title;
		role.NormalizedName = model.Title.ToUpper();

		await _roleRepository.UpdateAsync(role, CancellationToken.None);

		await _rolePermissionRepository.DeleteByRoleId(role.Id);

		List<RolePermission> permissions = model.Permissions.Select(x => new RolePermission()
		{
			ItemId = x.ItemId,
			ItemType = x.ItemType,
			RoleId = role.Id
		}).ToList();

		await _rolePermissionRepository.AddRangeAsync(permissions, CancellationToken.None);

		return role.Id;
	}

	[HttpDelete("[action]/{id}")]
	public async ValueTask<bool> Delete(Guid id)
	{
		var role = await _roleRepository.GetByIdAsync(CancellationToken.None, id);
		if (role == null)
			throw new AppException(ResponseStatusCode.NotFound.ToDisplayName(), ResponseStatusCode.NotFound.ToValue());

		await _roleRepository.DeleteAsync(role, CancellationToken.None);

		return true;
	}
}
