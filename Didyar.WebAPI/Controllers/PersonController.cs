using Didyar.Application.Constants;
using Didyar.Application.ExtensionMethods;
using Didyar.Application.Repositories.Identitty;
using Didyar.Application.Repositories.System;
using Didyar.Application.Utils;
using Didyar.Domain.DTOs.Identity.Persons;
using Didyar.Domain.DTOs.Identity.Users;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.Entities.Identity;
using Didyar.Domain.Entities.System;
using Didyar.Domain.Enums;
using Didyar.WebAPI.Attributes;
using Didyar.WebAPI.Services;
using Didyar.WebAPI.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Didyar.WebAPI.Controllers;

[Route("[controller]")]
[ApiController]
[JwtAuthorize]
public class PersonController : ControllerBase
{
	private readonly IPersonRepository _personRepository;
	private readonly IPersonPhotoRepository _personPhotoRepository;
	private readonly IDepartmentPersonRepository _departmentPersonRepository;
	private readonly EventService _eventService;

	public PersonController(IPersonRepository personRepository, IPersonPhotoRepository personPhotoRepository, IDepartmentPersonRepository departmentPersonRepository, EventService eventService)
	{
		_personRepository = personRepository;
		_personPhotoRepository = personPhotoRepository;
		_departmentPersonRepository = departmentPersonRepository;
		_eventService = eventService;
	}

	[HttpPost("[action]")]
	public async ValueTask<PaginationResponseDto<PersonListDto>> Get(PersonListRequestDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();
		Guid userId = HttpContext.GetUserId();

		var result = await _personRepository.GetList(model, companyId, userId);

		return result;
	}

	[HttpPost("[action]/{personId}")]
	public async ValueTask<PersonDto> Get(Guid personId)
	{
		var result = await _personRepository.GetById(personId);

		return result;
	}

	[HttpPost("[action]")]
	public async ValueTask<List<ItemListDto>> GetItemList()
	{
		Guid companyId = HttpContext.GetCompanyId();
		Guid userId = HttpContext.GetUserId();

		var result = await _personRepository.GetItemList(companyId, userId);

		return result;
	}

	[HttpGet("[action]")]
	[AllowAnonymous]
	public async Task<List<PersonDto>> GetPersons(DateTime? lastUpdateDateTime, int pageIndex, int pageSize)
	{
		var companyId = HttpContext.GetCompanyId();

		var result = await _personRepository.GetPersons(companyId, lastUpdateDateTime, pageIndex, pageSize);
		return result;
	}

	[HttpGet("[action]")]
	[AllowAnonymous]
	public async Task<PersonDto> GetPersonById(Guid personId)
	{
		var companyId = HttpContext.GetCompanyId();

		var result = await _personRepository.GetPersonById(personId);
		return result;
	}

	[HttpPost("[action]")]
	public async ValueTask<Guid> Create([FromBody] InsertPersonDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		Person person = new Person()
		{
			CompanyId = companyId,
			FirstName = model.FirstName,
			LastName = model.LastName,
			PersonnelCode = model.PersonnelCode,
			PhoneNumber = model.PhoneNumber,
			Email = model.Email,
			NationalCode = model.NationalCode,
		};

		await _personRepository.AddAsync(person, CancellationToken.None);

		List<PersonPhoto> personPhotos = new List<PersonPhoto>();
		foreach (var photo in model.Photos)
		{
			PersonPhoto personPhoto = new PersonPhoto()
			{
				PersonId = person.PersonId,
				Photo = ImageCompressor.CompressBase64(photo)
			};

			personPhotos.Add(personPhoto);
		}

		await _personPhotoRepository.AddRangeAsync(personPhotos, CancellationToken.None);

		var departmentPersons = model.DepartmentIds.Select(x => new DepartmentPerson()
		{
			PersonId = person.PersonId,
			DepartmentId = x
		}).ToList();
		await _departmentPersonRepository.AddRangeAsync(departmentPersons, default);

		await _eventService.PublishAsync(new EventDto()
		{
			Key = EventKeys.PersonAdd,
			Data = person.PersonId
		});

		return person.PersonId;
	}

	[HttpPost("[action]")]
	public async ValueTask<Guid> Update([FromBody] UpdatePersonDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		Person? person = await _personRepository.GetByIdAsync(CancellationToken.None, model.PersonId);

		if (person == null)
		{
			throw new AppException("پرسنل با این مشخصات یافت نشد", ResponseStatusCode.NotFound.ToValue());
		}

		person.CompanyId = companyId;
		person.FirstName = model.FirstName;
		person.LastName = model.LastName;
		person.PersonnelCode = model.PersonnelCode;
		person.NationalCode = model.NationalCode;
		person.Email = model.Email;
		person.PhoneNumber = model.PhoneNumber;

		await _personRepository.UpdateAsync(person, CancellationToken.None);

		await _personPhotoRepository.DeleteByPersonId(model.PersonId);

		List<PersonPhoto> personPhotos = new List<PersonPhoto>();
		foreach (var photo in model.Photos)
		{
			PersonPhoto personPhoto = new PersonPhoto()
			{
				PersonId = person.PersonId,
				Photo = ImageCompressor.CompressBase64(photo)
			};

			personPhotos.Add(personPhoto);
		}

		await _personPhotoRepository.AddRangeAsync(personPhotos, CancellationToken.None);

		await _departmentPersonRepository.Entities.Where(x => x.PersonId == model.PersonId).ExecuteDeleteAsync();
		var departmentPersons = model.DepartmentIds.Select(x => new DepartmentPerson()
		{
			PersonId = person.PersonId,
			DepartmentId = x
		}).ToList();
		await _departmentPersonRepository.AddRangeAsync(departmentPersons, default);

		await _eventService.PublishAsync(new EventDto()
		{
			Key = EventKeys.PersonUpdate,
			Data = person.PersonId
		});

		return person.PersonId;
	}

	[HttpDelete("[action]/{id}")]
	public async ValueTask<bool> Delete(Guid id)
	{
		var person = await _personRepository.GetByIdAsync(CancellationToken.None, id);
		if (person == null)
			throw new AppException(ResponseStatusCode.NotFound.ToDisplayName(), ResponseStatusCode.NotFound.ToValue());

		await _personRepository.DeleteAsync(person, CancellationToken.None);

		await _eventService.PublishAsync(new EventDto()
		{
			Key = EventKeys.PersonDelete,
			Data = person.PersonId
		});

		return true;
	}
}
