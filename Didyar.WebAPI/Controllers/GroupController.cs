using Didyar.Application.Constants;
using Didyar.Application.ExtensionMethods;
using Didyar.Application.Repositories.System;
using Didyar.Domain.DTOs.Core.Gates;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.DTOs.System.Groups;
using Didyar.Domain.Entities.Core;
using Didyar.Domain.Entities.System;
using Didyar.Domain.Enums;
using Didyar.WebAPI.Attributes;
using Didyar.WebAPI.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Didyar.WebAPI.Controllers;

[Route("[controller]")]
[ApiController]
[JwtAuthorize]
public class GroupController : ControllerBase
{
	private readonly IGroupRepository _groupRepository;
	private readonly IGroupItemRepository _groupItemRepository;

	public GroupController(IGroupRepository groupRepository, IGroupItemRepository groupItemRepository)
	{
		_groupRepository = groupRepository;
		_groupItemRepository = groupItemRepository;
	}

	[HttpPost("[action]")]
	public async ValueTask<List<GroupListDto>> Get(GroupListRequestDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();
		Guid userId = HttpContext.GetUserId();

		var result = await _groupRepository.GetList(model, companyId, userId);

		return result;
	}

	[HttpPost("[action]/{groupId}")]
	public async ValueTask<GroupDto> Get(Guid groupId)
	{
		var result = await _groupRepository.GetById(groupId);

		return result;
	}

	[HttpPost("[action]")]
	public async Task<List<ItemListDto>> GetItemList()
	{
		Guid companyId = HttpContext.GetCompanyId();
		Guid userId = HttpContext.GetUserId();

		var res = await _groupRepository.GetItemList(companyId, userId);

		return res;
	}

	[HttpPost("[action]")]
	public async ValueTask<Guid> Create([FromBody] InsertGroupDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		var group = new Group
		{
			CompanyId = companyId,
			Name = model.Name,
			ParentGroupId = model.ParentGroupId ?? Guid.Parse("11111111-1111-1111-1111-111111111111"),
			ManagerPersonId = model.ManagerPersonId,
			Items = model.Items.Select(x => new GroupItem()
			{
				ItemId = x.ItemId,
				ItemType = x.ItemType,
			}).ToList()
		};

		await _groupRepository.AddAsync(group, CancellationToken.None);

		return group.GroupId;
	}

	[HttpPost("[action]")]
	public async ValueTask<Guid> Update([FromBody] UpdateGroupDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		Group? group = await _groupRepository.Entities
			.FirstOrDefaultAsync(x => x.GroupId == model.GroupId);

		if (group == null)
		{
			throw new AppException("گروه با این مشخصات یافت نشد", ResponseStatusCode.NotFound.ToValue());
		}

		group.Name = model.Name;

		await _groupItemRepository.Entities.Where(x => x.GroupId == model.GroupId).ExecuteDeleteAsync();

		group.Items = model.Items.Select(x => new GroupItem()
		{
			ItemId = x.ItemId,
			ItemType = x.ItemType,
		}).ToList();

		await _groupRepository.UpdateAsync(group, CancellationToken.None, clearChangeTracker: false);

		return group.GroupId;
	}

	[HttpPost("[action]/{id}")]
	public async ValueTask<bool> Delete(Guid id)
	{
		var group = await _groupRepository.GetByIdAsync(CancellationToken.None, id);
		if (group == null)
			throw new AppException(ResponseStatusCode.NotFound.ToDisplayName(), ResponseStatusCode.NotFound.ToValue());

		await _groupItemRepository.Entities.Where(x => x.GroupId == id).ExecuteDeleteAsync();
		await _groupRepository.DeleteAsync(group, CancellationToken.None);

		return true;
	}
}
