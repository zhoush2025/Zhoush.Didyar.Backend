using Didyar.Application.Common.Interfaces;
using Didyar.Application.Constants;
using Didyar.Application.Repositories.Identitty;
using Didyar.Domain.Entities.Identity;
using Didyar.Domain.Entities.Shared;
using Didyar.Domain.Enums;
using Didyar.Infrastructure.Context;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.EntityFrameworkCore;

namespace Didyar.Infrastructure.Implementations.Identity;

public class UserPermissionRepository : BaseRepository<UserPermission>, IUserPermissionRepository
{
	private readonly DatabaseContext _context;
	private readonly ICurrentUser _currentUser;
	public UserPermissionRepository(DatabaseContext context, ICurrentUser currentUser) : base(context)
	{
		_context = context;
		_currentUser = currentUser;
	}

	public async ValueTask<AccessibleItemsResult> GetAccessibleItemIds(UserPermissionItemType itemType)
	{
		var userId = _currentUser.UserId;

		var powerUserSetting = await _context.Settings
			.Where(x => x.Key == SettingKeys.PowerUserId ||
						x.Key == SettingKeys.SysadminRoleId)
			.ToListAsync();

		var powerUserId = GetSettingGuid(powerUserSetting, SettingKeys.PowerUserId);
		var sysadminRoleId = GetSettingGuid(powerUserSetting, SettingKeys.SysadminRoleId);

		var isPowerUser = userId == powerUserId;

		var userRoleId = await _context.UserRoles
			.Where(x => x.UserId == userId)
			.Select(x => x.RoleId)
			.FirstOrDefaultAsync();

		var isSysadmin = userRoleId != Guid.Empty &&
						 userRoleId == sysadminRoleId;


		if ((isPowerUser || isSysadmin) && _currentUser.GroupIds == null)
		{
			return AllAccessResult();
		}


		var user = await _context.Users
			.Include(x => x.Permissions)
			.FirstOrDefaultAsync(x => x.Id == userId);


		if (user == null)
		{
			return EmptyResult();
		}


		switch (itemType)
		{
			case UserPermissionItemType.Role:
			case UserPermissionItemType.Group:
			case UserPermissionItemType.Department:

				if ((itemType == UserPermissionItemType.Department && isSysadmin) ||
					isPowerUser)
				{
					return AllAccessResult();
				}

				return new AccessibleItemsResult
				{
					AccessToAll = isPowerUser,
					ItemIds = user.Permissions
						.Where(x => x.ItemType == itemType)
						.Select(x => x.ItemId)
						.ToList()
				};


			case UserPermissionItemType.Vehicle:
			case UserPermissionItemType.Person:
				return await GetAccessibleItemsByDepartmentAsync(
					user,
					itemType);
		}


		return EmptyResult();
	}

	private async ValueTask<AccessibleItemsResult> GetAccessibleItemsByGroupAsync(User user, UserPermissionItemType itemType)
	{
		var groupIds = user.Permissions
			.Where(x => x.ItemType == UserPermissionItemType.Group)
			.Select(x => x.ItemId)
			.ToList();


		var groupItems = await _context.GroupItems
			.Where(x => groupIds.Contains(x.GroupId))
			.Select(x => x.ItemId)
			.ToListAsync();

		List<Guid>? filteredGroupItems = null;
		if (_currentUser.GroupIds != null)
		{
			filteredGroupItems = await _context.GroupItems
					.Where(x => _currentUser.GroupIds.Contains(x.GroupId))
					.Select(x => x.ItemId)
					.ToListAsync();
		}

		if (itemType == UserPermissionItemType.Vehicle)
		{
			var ids = await _context.Vehicles
				.Where(x =>
					(filteredGroupItems == null && (groupItems.Contains(x.VehicleId) || !_context.GroupItems.Any(y => y.ItemId == x.VehicleId)))
					|| (filteredGroupItems != null && filteredGroupItems.Contains(x.VehicleId))
				)
				.Select(x => x.VehicleId)
				.ToListAsync();


			return new AccessibleItemsResult
			{
				AccessToAll = false,
				ItemIds = ids
			};
		}


		if (itemType == UserPermissionItemType.Person)
		{
			var ids = await _context.Persons
				.Where(x =>
					(filteredGroupItems == null && (groupItems.Contains(x.PersonId) || !_context.GroupItems.Any(y => y.ItemId == x.PersonId)))
					|| (filteredGroupItems != null && filteredGroupItems.Contains(x.PersonId))
				)
				.Select(x => x.PersonId)
				.ToListAsync();


			return new AccessibleItemsResult
			{
				AccessToAll = false,
				ItemIds = ids
			};
		}


		return EmptyResult();
	}

	private async ValueTask<AccessibleItemsResult> GetAccessibleItemsByDepartmentAsync(User user, UserPermissionItemType itemType)
	{
		var departmentIds = user.Permissions
			.Where(x => x.ItemType == UserPermissionItemType.Department)
			.Select(x => x.ItemId)
			.ToList();


		var departments = await _context.Departments
			.Include(x => x.Vehicles)
			.Include(x => x.Persons)
			.Where(x => departmentIds.Contains(x.DepartmentId))
			.ToListAsync();

		var accessibleVehicleIds = departments
			.SelectMany(x => x.Vehicles)
			.Select(x => x.VehicleId)
			.Distinct()
			.ToList();

		var accessiblePersonIds = departments
			.SelectMany(x => x.Persons)
			.Select(x => x.PersonId)
			.Distinct()
			.ToList();


		if (itemType == UserPermissionItemType.Department)
		{
			return new AccessibleItemsResult
			{
				AccessToAll = false,
				ItemIds = departmentIds
			};
		}

		if (itemType == UserPermissionItemType.Vehicle)
		{
			var ids = await _context.Vehicles
				.Where(x =>
					(accessibleVehicleIds.Contains(x.VehicleId) || !_context.GroupItems.Any(y => y.ItemId == x.VehicleId))
				)
				.Select(x => x.VehicleId)
				.ToListAsync();


			return new AccessibleItemsResult
			{
				AccessToAll = false,
				ItemIds = ids
			};
		}


		if (itemType == UserPermissionItemType.Person)
		{
			var ids = await _context.Persons
				.Where(x =>
					(accessiblePersonIds.Contains(x.PersonId) || !_context.GroupItems.Any(y => y.ItemId == x.PersonId))
				)
				.Select(x => x.PersonId)
				.ToListAsync();


			return new AccessibleItemsResult
			{
				AccessToAll = false,
				ItemIds = ids
			};
		}


		return EmptyResult();
	}

	private static Guid GetSettingGuid(IEnumerable<Setting> settings, string key)
	{
		var value = settings
			.FirstOrDefault(x => x.Key == key)
			?.Value;

		return Guid.TryParse(value, out var id)
			? id
			: Guid.Empty;
	}


	private static AccessibleItemsResult AllAccessResult()
	{
		return new AccessibleItemsResult
		{
			AccessToAll = true,
			ItemIds = new List<Guid>()
		};
	}


	private static AccessibleItemsResult EmptyResult()
	{
		return new AccessibleItemsResult
		{
			AccessToAll = false,
			ItemIds = new List<Guid>()
		};
	}
}
