using Didyar.Application.Repositories.Identitty;
using Didyar.Domain.DTOs.Identity.Persons;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.Entities.Identity;
using Didyar.Infrastructure.Context;
using Didyar.Infrastructure.Helpers;
using DocumentFormat.OpenXml.ExtendedProperties;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.Design;

namespace Didyar.Infrastructure.Implementations.Identity;

public class PersonRepository : BaseRepository<Person>, IPersonRepository
{
	private readonly DatabaseContext _context;
	private readonly IUserPermissionRepository _userPermissionRepository;
	public PersonRepository(DatabaseContext context, IUserPermissionRepository userPermissionRepository) : base(context)
	{
		_context = context;
		_userPermissionRepository = userPermissionRepository;
	}

	public async ValueTask<PersonDto> GetById(Guid personId)
	{
		var result = await _context.Persons
			.Where(x => x.PersonId == personId)
			.Select(x => new PersonDto()
			{
				PersonId = personId,
				FirstName = x.FirstName,
				LastName = x.LastName,
				PersonnelCode = x.PersonnelCode,
				Photos = x.Photos.Select(y => y.Photo).ToList(),
				NationalCode = x.NationalCode,
				Email = x.Email,
				PhoneNumber = x.PhoneNumber,
				DepartmentIds = x.Departments.Select(x => x.DepartmentId).ToList()
			}).FirstOrDefaultAsync();

		return result;
	}

	public async ValueTask<List<ItemListDto>> GetItemList(Guid companyId, Guid userId)
	{
		var userPermissions = await _userPermissionRepository.GetAccessibleItemIds(Domain.Enums.UserPermissionItemType.Person);

		var result = await _context.Persons
			.Where(x => x.CompanyId == companyId && (userPermissions.AccessToAll == true || userPermissions.ItemIds.Contains(x.PersonId)))
			.Select(x => new ItemListDto()
			{
				Id = x.PersonId,
				Text = $"{x.FirstName} {x.LastName}"
			}).ToListAsync();

		return result;
	}

	public async ValueTask<PaginationResponseDto<PersonListDto>> GetList(PersonListRequestDto model, Guid companyId, Guid userId)
	{
		if (!string.IsNullOrEmpty(model.Filter))
			model.Filter = model.Filter.ToLower();

		var userPermissions = await _userPermissionRepository.GetAccessibleItemIds(Domain.Enums.UserPermissionItemType.Person);

		var query = _context.Persons
						.Where(x => x.IsDeleted == false && x.CompanyId == companyId &&
								    (userPermissions.AccessToAll == true || userPermissions.ItemIds.Contains(x.PersonId)) &&
									(string.IsNullOrEmpty(model.Filter) ||
									x.FirstName.ToLower().Contains(model.Filter) ||
									x.LastName.ToLower().Contains(model.Filter) ||
									x.PersonnelCode.Contains(model.Filter)))
						.Include(x => x.User)
						.OrderByDescending(x => x.InsertDateTime)
						.Select(x => new PersonListDto()
						{
							PersonId = x.PersonId,
							FirstName = x.FirstName,
							LastName = x.LastName,
							PersonnelCode = x.PersonnelCode,
							HasUser = x.User != null,
							PhoneNumber = x.PhoneNumber,
							Email = x.Email,
							NationalCode = x.NationalCode,
						})
						.AsQueryable();

		var paginationRequest = new PaginationRequestDto()
		{
			PageIndex = model.PageIndex,
			PageSize = model.PageSize,
		};

		var paginationResponse = await PaginationHelper.PaginateAsync(query, paginationRequest, CancellationToken.None);
		return paginationResponse;
	}
	public async ValueTask<PersonDto> GetPersonById(Guid personId)
	{
		var result = await _context.Persons
			.Where(x => x.PersonId == personId)
			.Select(x => new PersonDto()
			{
				FirstName = x.FirstName,
				LastName = x.LastName,
				PersonnelCode = x.PersonnelCode,
				PersonId = x.PersonId,
				Photos = x.Photos.Select(y => y.Photo).ToList()
			}).FirstOrDefaultAsync();

		return result;
	}

	public async ValueTask<List<PersonDto>> GetPersons(Guid companyId, DateTime? lastUpdateDateTime, int pageIndex, int pageSize)
	{
		var result = await _context.Persons
			.Where(x => x.CompanyId == companyId && (lastUpdateDateTime == null || x.InsertDateTime >= lastUpdateDateTime || x.UpdateDateTime >= lastUpdateDateTime))
			.Skip((pageIndex - 1) * pageSize)
			.Take(pageSize)
			.Select(x => new PersonDto()
			{
				FirstName = x.FirstName,
				LastName= x.LastName,
				PersonnelCode = x.PersonnelCode,
				PersonId = x.PersonId,
				Photos = x.Photos.Select(y => y.Photo).ToList()
			}).ToListAsync();

		return result;
	}

	public async ValueTask<bool> IsPhoneNumberExists(string phoneNumber)
	{
		var result = await _context.Persons.AnyAsync(x => x.PhoneNumber == phoneNumber);

		return result;
	}

	public async ValueTask<bool> RegisterBaleChatId(string phoneNumber, string chatId)
	{
		var people = await _context.Persons.Where(x => x.PhoneNumber == phoneNumber).ToListAsync();

		foreach (var person in people)
		{
			person.BaleChatId = chatId;
			await UpdateAsync(person, default);
		}

		return true;
	}
}
