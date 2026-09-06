using Didyar.Application.Repositories.Identitty;
using Didyar.Domain.DTOs.Identity.Persons;
using Didyar.Domain.DTOs.Identity.RolePermissions;
using Didyar.Domain.DTOs.Identity.Roles;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.Entities.Identity;
using Didyar.Domain.Enums;
using Didyar.Infrastructure.Context;
using Didyar.Infrastructure.Helpers;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.EntityFrameworkCore;

namespace Didyar.Infrastructure.Implementations.Identity;

public class RoleRepository : BaseRepository<Role>, IRoleRepository
{
	private readonly DatabaseContext _context;
	private readonly IUserRepository _userRepository;
	private readonly IUserPermissionRepository _userPermissionRepository;
	public RoleRepository(DatabaseContext context, IUserRepository userRepository, IUserPermissionRepository userPermissionRepository) : base(context)
	{
		_context = context;
		_userRepository = userRepository;
		_userPermissionRepository = userPermissionRepository;
	}

	public async ValueTask<PaginationResponseDto<RoleListDto>> GetList(RoleListRequestDto model, Guid companyId, Guid userId)
	{
		var userPermissions = await _userPermissionRepository.GetAccessibleItemIds( UserPermissionItemType.Role);

		var query = _context.Roles
			.Include(x => x.RolePermissions)
			.Where(x => (x.CompanyId == companyId || x.CompanyId == Guid.Empty)
			&& (string.IsNullOrEmpty(model.Filter) || x.Name.Contains(model.Filter))
			&& x.IsDeleted == false
			&& (userPermissions.AccessToAll == true || userPermissions.ItemIds.Contains(x.Id)))
			.OrderByDescending(x => x.InsertDateTime)
			.Select(x => new RoleListDto()
			{
				RoleId = x.Id,
				Title = x.Name,
			}).AsQueryable();

		var paginationRequest = new PaginationRequestDto()
		{
			PageIndex = model.PageIndex,
			PageSize = model.PageSize,
		};

		var paginationResponse = await PaginationHelper.PaginateAsync(query, paginationRequest, CancellationToken.None);

		return paginationResponse;
	}

	public async ValueTask<RoleDto> GetById(Guid roleId)
	{
		var result = await _context.Roles
			.Where(x => x.Id == roleId && x.IsDeleted == false)
			.Include(x => x.RolePermissions)
			.Select(x => new RoleDto()
			{
				RoleId = x.Id,
				Title = x.Name,
				Permissions = x.RolePermissions.Select(x => new RolePermissionDto()
				{
					ItemId = x.ItemId,
					ItemType = x.ItemType,
					RolePermissionId = x.RolePermissionId
				}).ToList()
			}).FirstOrDefaultAsync();

		return result;
	}

	public async ValueTask<List<ItemListDto>> GetItemList(Guid companyId, Guid userId)
	{
		var userPermissions = await _userPermissionRepository.GetAccessibleItemIds(UserPermissionItemType.Role);

		var result = await _context.Roles
			.Where(x => (x.CompanyId == companyId || x.CompanyId == Guid.Empty) && x.IsDeleted == false
				&& (userPermissions.AccessToAll == true || userPermissions.ItemIds.Contains(x.Id))
			)
			.Select(x => new ItemListDto()
			{
				Id = x.Id,
				Text = x.Name
			}).ToListAsync();

		return result;
	}

	public async ValueTask<bool> CheckExists(string name, Guid companyId, Guid? roleId)
	{
		var result = await _context.Roles
			.Where(x => (x.CompanyId == companyId || x.CompanyId == Guid.Empty)
				&& (x.Name.Trim() == name.Trim())
				&& (roleId == null || x.Id != roleId)
			).AnyAsync();

		return result;
	}
}
