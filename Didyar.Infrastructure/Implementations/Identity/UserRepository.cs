using Dapper;
using Didyar.Application.Constants;
using Didyar.Application.Repositories.Identitty;
using Didyar.Domain.DTOs.Identity.Roles;
using Didyar.Domain.DTOs.Identity.Users;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.Entities.Identity;
using Didyar.Domain.Enums;
using Didyar.Infrastructure.Context;
using Didyar.Infrastructure.Helpers;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Didyar.Infrastructure.Implementations.Identity;

public class UserRepository : IUserRepository
{
	private readonly DatabaseContext _context;
	private readonly UserManager<User> _userManager;
	private readonly RoleManager<Role> _roleManager;
	private readonly ISettingRepository _settingRepository;
	private readonly IUserPermissionRepository _userPermissionRepository;

	public UserRepository(DatabaseContext context, UserManager<User> userManager, RoleManager<Role> roleManager, ISettingRepository settingRepository, IUserPermissionRepository userPermissionRepository)
	{
		_context = context;
		_userManager = userManager;
		_roleManager = roleManager;
		_settingRepository = settingRepository;
		_userPermissionRepository = userPermissionRepository;
	}

	public async ValueTask<UserDto> GetById(Guid userId, Guid companyId)
	{
		var user = await _context.Users
			.Include(x => x.Person)
			.Include(x => x.Permissions)
			.Where(x => x.Id == userId).FirstOrDefaultAsync();

		var roles = await _userManager.GetRolesAsync(user);

		Guid? roleId = null;
		if(roles.Count > 0)
		{
			string roleName = roles.FirstOrDefault()!;

			var role = await _context.Roles
				.Where(x => x.Name == roleName && (x.CompanyId == companyId || x.CompanyId == Guid.Empty))
				.FirstOrDefaultAsync();

			roleId = role?.Id;
		}

		var result = new UserDto()
		{
			UserId = user.Id,
			Username = user.UserName!,
			Email = user.Person?.Email,
			FirstName = user.Person?.FirstName,
			LastName = user.Person?.LastName,
			NationalCode = user.Person?.NationalCode,
			Phone = user.Person?.PhoneNumber,
			RoleId = roleId,
			Permissions = new InsertUserPermissionDto()
			{
				RoleIds = user.Permissions.Where(x => x.ItemType == UserPermissionItemType.Role).Select(x => x.ItemId).ToList(),
				DepartmentIds = user.Permissions.Where(x => x.ItemType == UserPermissionItemType.Department).Select(x => x.ItemId).ToList(),
			}
		};

		return result;
	}

	public async ValueTask<PaginationResponseDto<UserListDto>> GetList(UserListRequestDto model, Guid companyId, Guid userId)
	{
		var powerUserSetting = await _settingRepository.GetSettingByKey(SettingKeys.PowerUserId);
		Guid powerUserId = Guid.Parse(powerUserSetting.Value);

		bool isPowerUser = userId == powerUserId;

		var userPermissions = await _userPermissionRepository.GetAccessibleItemIds(UserPermissionItemType.Person);

		var query = _context.Users
			.Where(x => x.CompanyId == companyId
			&& (userPermissions.AccessToAll == true || userPermissions.ItemIds.Contains(x.PersonId ?? Guid.Empty))
			&& (string.IsNullOrEmpty(model.Filter) || x.UserName!.Contains(model.Filter))
			&& x.IsDeleted == false
			&& (isPowerUser || x.Id != powerUserId))
			.Include(x => x.Person)
			.OrderByDescending(x => x.InsertDateTime).AsQueryable();

		var paginationRequest = new PaginationRequestDto()
		{
			PageIndex = model.PageIndex,
			PageSize = model.PageSize,
		};


		var paginationResponse = await PaginationHelper.PaginateAsync(query, paginationRequest, CancellationToken.None);

		var result = new PaginationResponseDto<UserListDto>()
		{
			TotalPageCount = paginationResponse.TotalPageCount,
			Data = new List<UserListDto>()
		};

		foreach (var user in paginationResponse.Data)
		{
			var userRoles = await _userManager.GetRolesAsync(user);

			var userDto = new UserListDto()
			{
				Email = user.Person?.Email ?? "",
				FullName = user.Person?.FirstName + ' ' + user.Person?.LastName,
				NationalCode = user.Person?.NationalCode,
				PhoneNumber = user.Person?.PhoneNumber ?? "",
				Role = userRoles.FirstOrDefault(),
				UserId = user.Id,
				Username = user.UserName!
			};

			result.Data.Add(userDto);
		}

		return result;
	}

	public async ValueTask<InfoUserDto> GetUserInfo(Guid userId)
	{
		var user = await _context.Users.Include(x => x.Person).FirstOrDefaultAsync(x => x.Id == userId);
		var powerUserSetting = await _context.Settings.FirstOrDefaultAsync(x => x.Key == SettingKeys.PowerUserId);

		var userRole = await _context.UserRoles.FirstOrDefaultAsync(x => x.UserId == userId);

		var role = await _context.Roles.FindAsync(userRole?.RoleId);

		bool isPowerUser = userId == Guid.Parse(powerUserSetting!.Value);

		var result = new InfoUserDto((user?.Person?.FirstName + ' ' + user?.Person?.LastName) ?? string.Empty, role?.Name ?? string.Empty, isPowerUser, user?.CompanyId ?? Guid.Empty);

		return result;
	}

	public async ValueTask<IEnumerable<UserPermissionDto>> GetUserPermissions(Guid userId, PlatformType platform)
	{
		using var connection = new SqlConnection(_context.Database.GetConnectionString());
		var result = await connection.QueryAsync<UserPermissionDto>(
			"[Identity].[GetUserPermissions]",
			new { PlatfromType = platform, UserId = userId },
			commandType: CommandType.StoredProcedure
		);

		return result;
	}
}
