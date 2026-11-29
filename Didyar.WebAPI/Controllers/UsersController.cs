using Didyar.Application.Constants;
using Didyar.Application.ExtensionMethods;
using Didyar.Application.Repositories.Identitty;
using Didyar.Domain.DTOs.Identity.Roles;
using Didyar.Domain.DTOs.Identity.Users;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.Entities.Identity;
using Didyar.Domain.Enums;
using Didyar.Infrastructure.Implementations.Identity;
using Didyar.WebAPI.Attributes;
using Didyar.WebAPI.Utils;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Didyar.WebAPI.Controllers;

[Route("[controller]")]
[ApiController]
[JwtAuthorize]
public class UsersController : ControllerBase
{
	private readonly UserManager<User> _userManager;
	private readonly RoleManager<Role> _roleManager;
	private readonly IUserRepository _userRepository;
	private readonly IPersonRepository _personRepository;
	private readonly IUserPermissionRepository _userPermissionRepository;

	public UsersController(UserManager<User> userManager, RoleManager<Role> roleManager, IUserRepository userRepository, IPersonRepository personRepository, IUserPermissionRepository userPermissionRepository)
	{
		_userManager = userManager;
		_roleManager = roleManager;
		_userRepository = userRepository;
		_personRepository = personRepository;
		_userPermissionRepository = userPermissionRepository;
	}

	[HttpPost("[action]")]
	public async ValueTask<PaginationResponseDto<UserListDto>> Get(UserListRequestDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();
		Guid userId = HttpContext.GetUserId();

		var result = await _userRepository.GetList(model, companyId, userId);

		return result;
	}

	[HttpPost("[action]/{userId}")]
	public async ValueTask<UserDto> Get(Guid userId)
	{
		Guid companyId = HttpContext.GetCompanyId();

		var result = await _userRepository.GetById(userId, companyId);

		return result;
	}

	[HttpPost("[action]")]
	public async ValueTask<InsertUserResultDto> Create([FromBody] InsertUserDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		var isExistsUser = await _userManager.FindByNameAsync(model.Username);
		if (isExistsUser != null)
			throw new AppException("نام کاربری وارد شده تکراری است", ResponseStatusCode.FormValidationFailed.ToValue());

		User user = new User()
		{
			Id = Guid.NewGuid(),
			Email = model.Email,
			PhoneNumber = model.Phone ?? "",
			UserName = model.Username,
			NormalizedEmail = model.Email?.ToUpper() ?? "",
			NormalizedUserName = model.Username.ToUpper(),
			InsertDateTime = DateTime.Now,
			CompanyId = companyId,
			Person = new Person()
			{
				FirstName = model.FirstName,
				LastName = model.LastName,
				NationalCode = model.NationalCode,
				PhoneNumber = model.Phone,
				CompanyId = companyId,
				Email = model.Email,
			}
		};

		var insertResult = await _userManager.CreateAsync(user, model.Password);

		var userPermissions = new List<UserPermission>();

		userPermissions.AddRange(model.Permissions.RoleIds.Select(x => new UserPermission()
		{
			ItemId = x,
			ItemType = UserPermissionItemType.Role,
			UserId = user.Id,
		}));

		userPermissions.AddRange(model.Permissions.DepartmentIds.Select(x => new UserPermission()
		{
			ItemId = x,
			ItemType = UserPermissionItemType.Department,
			UserId = user.Id,
		}));


		if (!insertResult.Succeeded)
			throw new AppException(ResponseStatusCode.BadRequest.ToDisplayName(), ResponseStatusCode.BadRequest.ToValue());

		var role = await _roleManager.FindByIdAsync(model.RoleId?.ToString() ?? Guid.Empty.ToString());
		if (role != null)
		{
			await _userManager.AddToRoleAsync(user, role.Name);
		}

		await _userPermissionRepository.AddRangeAsync(userPermissions, default);

		var result = new InsertUserResultDto()
		{
			UserId = user.Id
		};

		return result;
	}

	[HttpPost("[action]")]
	public async ValueTask<InsertUserResultDto> CreateUserForPerson([FromBody] InsertUserForPersonDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		var isExistsUser = await _userManager.FindByNameAsync(model.Username);
		if (isExistsUser != null)
			throw new AppException("نام کاربری وارد شده تکراری است", ResponseStatusCode.FormValidationFailed.ToValue());

		Person person = await _personRepository.GetByIdAsync(default, model.PersonId);

		User user = new User()
		{
			Id = Guid.NewGuid(),
			Email = person.Email,
			PhoneNumber = person.PhoneNumber ?? "",
			UserName = model.Username,
			NormalizedEmail = person.Email?.ToUpper() ?? "",
			NormalizedUserName = model.Username.ToUpper(),
			InsertDateTime = DateTime.Now,
			CompanyId = companyId,
			PersonId = model.PersonId
		};

		var insertResult = await _userManager.CreateAsync(user, model.Password);

		if (!insertResult.Succeeded)
			throw new AppException(ResponseStatusCode.BadRequest.ToDisplayName(), ResponseStatusCode.BadRequest.ToValue());

		var role = await _roleManager.FindByIdAsync(model.RoleId.ToString() ?? Guid.Empty.ToString());
		if (role != null)
		{
			await _userManager.AddToRoleAsync(user, role.Name!);
		}

		var result = new InsertUserResultDto()
		{
			UserId = user.Id
		};

		return result;
	}

	[HttpPost("[action]")]
	public async ValueTask<UpdateUserResultDto> Update([FromBody] UpdateUserDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		var user = await _userManager.FindByIdAsync(model.UserId.ToString());
		if (user == null)
			throw new AppException(ResponseStatusCode.NotFound.ToDisplayName(), ResponseStatusCode.NotFound.ToValue());

		var isExistsUser = await _userManager.FindByNameAsync(model.Username);
		if (isExistsUser != null && isExistsUser.Id != model.UserId)
			throw new AppException("نام کاربری وارد شده تکراری است", ResponseStatusCode.FormValidationFailed.ToValue());

		if (model.ChangePassword)
		{
			var changePasswordResult = await _userManager.ChangePasswordAsync(user, model.OldPassword, model.NewPassword);

			if (!changePasswordResult.Succeeded)
			{
				throw new AppException("کلمه عبور وارد شده اشتباه است", ResponseStatusCode.BadRequest.ToValue());
			}
		}

		if(user.PersonId == null)
		{
			Person person = new Person()
			{
				FirstName = model.FirstName,
				LastName = model.LastName,
				NationalCode = model.NationalCode,
				PhoneNumber = model.Phone,
				CompanyId = companyId,
				Email = model.Email,
			};

			user.Person = person;	
		}
		else
		{
			Person person = await _personRepository.GetByIdAsync(default, user.PersonId);

			if(person == null)
			{
				person = new Person()
				{
					FirstName = model.FirstName,
					LastName = model.LastName,
					NationalCode = model.NationalCode,
					PhoneNumber = model.Phone,
					CompanyId = companyId,
					Email = model.Email,
				};

				user.Person = person;
			}
			else
			{
				person.FirstName = model.FirstName;
				person.LastName = model.LastName;
				person.NationalCode = model.NationalCode;
				person.PhoneNumber = model.Phone;
				person.Email = model.Email;

				await _personRepository.UpdateAsync(person, default);
			}
		}

		user.UserName = model.Username;
		user.Email = model.Email ?? "";
		user.NormalizedEmail = model.Email?.ToUpper();
		user.NormalizedUserName = model.Username.ToUpper();
		user.UpdateDateTime = DateTime.Now;

		await _userManager.UpdateAsync(user);

		var role = await _roleManager.FindByIdAsync(model.RoleId?.ToString() ?? Guid.Empty.ToString());
		if (role != null)
		{
			var currentRoles = await _userManager.GetRolesAsync(user);
			var removeRoleResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);
			if (removeRoleResult.Succeeded)
			{
				await _userManager.AddToRoleAsync(user, role.Name);
			}
		}

		var userPermissions = new List<UserPermission>();

		userPermissions.AddRange(model.Permissions.RoleIds.Select(x => new UserPermission()
		{
			ItemId = x,
			ItemType = UserPermissionItemType.Role,
			UserId = user.Id,
		}));

		userPermissions.AddRange(model.Permissions.DepartmentIds.Select(x => new UserPermission()
		{
			ItemId = x,
			ItemType = UserPermissionItemType.Department,
			UserId = user.Id,
		}));

		await _userPermissionRepository.Entities.Where(x => x.UserId == user.Id).ExecuteDeleteAsync();
		await _userPermissionRepository.AddRangeAsync(userPermissions, default);

		var result = new UpdateUserResultDto()
		{
			UserId = user.Id
		};

		return result;
	}

	[HttpDelete("[action]/{id}")]
	public async ValueTask<bool> Delete(Guid id)
	{
		var user = await _userManager.FindByIdAsync(id.ToString());
		if (user == null)
			throw new AppException(ResponseStatusCode.NotFound.ToDisplayName(), ResponseStatusCode.NotFound.ToValue());

		user.UserName += $"DELETED_{Guid.NewGuid()}";
		await _userManager.UpdateNormalizedUserNameAsync(user);

		await _userPermissionRepository.Entities.Where(x => x.UserId == user.Id).ExecuteDeleteAsync();
		await _userManager.DeleteAsync(user);

		return true;
	}
}
