using Didyar.Application.Constants;
using Didyar.Application.ExtensionMethods;
using Didyar.Application.Repositories.System;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.DTOs.System.Departments;
using Didyar.Domain.Entities.System;
using Didyar.Domain.Enums;
using Didyar.Infrastructure.Implementations.System;
using Didyar.WebAPI.Attributes;
using Didyar.WebAPI.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Didyar.WebAPI.Controllers;

[Route("[controller]")]
[ApiController]
[JwtAuthorize]
public class DepartmentController : ControllerBase
{
	private readonly IDepartmentRepository _departmentRepository;
	private readonly IDepartmentGateRepository _departmentGateRepository;
	private readonly IDepartmentPersonRepository _departmentPersonRepository;
	private readonly IDepartmentVehicleRepository _departmentVehicleRepository;

	public DepartmentController(IDepartmentRepository departmentRepository, IDepartmentGateRepository departmentGateRepository, IDepartmentPersonRepository departmentPersonRepository, IDepartmentVehicleRepository departmentVehicleRepository)
	{
		_departmentRepository = departmentRepository;
		_departmentGateRepository = departmentGateRepository;
		_departmentPersonRepository = departmentPersonRepository;
		_departmentVehicleRepository = departmentVehicleRepository;
	}

	[HttpPost("[action]")]
	public async ValueTask<List<DepartmentListDto>> Get(DepartmentListRequestDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		var result = await _departmentRepository.GetList(model, companyId);

		return result;
	}

	[HttpPost("[action]/{departmentId}")]
	public async ValueTask<DepartmentDto> Get(Guid departmentId)
	{
		var result = await _departmentRepository.GetById(departmentId);

		return result;
	}

	[HttpPost("[action]")]
	public async Task<List<DepartmentItemListDto>> GetItemList()
	{
		Guid companyId = HttpContext.GetCompanyId();

		var res = await _departmentRepository.GetItemList(companyId);

		return res;
	}

	[HttpPost("[action]")]
	public async ValueTask<Guid> Create([FromBody] InsertDepartmentDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		var Department = new Department
		{
			CompanyId = companyId,
			Name = model.Name,
			ParentId = model.ParentId ?? Guid.Parse("11111111-1111-1111-1111-111111111111"),
			ManagerPersonId = model.ManagerPersonId,
			Gates = model.GateIds.Select(x => new DepartmentGate()
			{
				GateId = x
			}).ToList(),
			Persons = model.PersonIds.Select(x => new DepartmentPerson()
			{
				PersonId = x,
			}).ToList(),
			Vehicles = model.VehicleIds.Select(x => new DepartmentVehicle()
			{
				VehicleId = x,
			}).ToList(),
		};

		await _departmentRepository.AddAsync(Department, CancellationToken.None);

		return Department.DepartmentId;
	}

	[HttpPost("[action]")]
	public async ValueTask<Guid> Update([FromBody] UpdateDepartmentDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		Department? department = await _departmentRepository.Entities.FirstOrDefaultAsync(x => x.DepartmentId == model.DepartmentId);

		if (department == null)
		{
			throw new AppException("واحد سازمانی با این مشخصات یافت نشد", ResponseStatusCode.NotFound.ToValue());
		}

		department.Name = model.Name;
		department.ManagerPersonId = model.ManagerPersonId;

		await _departmentGateRepository.Entities.Where(x => x.DepartmentId == model.DepartmentId).ExecuteDeleteAsync();
		department.Gates = model.GateIds.Select(x => new DepartmentGate()
		{
			GateId = x
		}).ToList();

		await _departmentPersonRepository.Entities.Where(x => x.DepartmentId == model.DepartmentId).ExecuteDeleteAsync();
		department.Persons = model.PersonIds.Select(x => new DepartmentPerson()
		{
			PersonId = x,
		}).ToList();

		await _departmentVehicleRepository.Entities.Where(x => x.DepartmentId == model.DepartmentId).ExecuteDeleteAsync();
		department.Vehicles = model.VehicleIds.Select(x => new DepartmentVehicle()
		{
			VehicleId = x,
		}).ToList();

		await _departmentRepository.UpdateAsync(department, CancellationToken.None, clearChangeTracker: false);

		return department.DepartmentId;
	}

	[HttpPost("[action]/{id}")]
	public async ValueTask<bool> Delete(Guid id)
	{
		var Department = await _departmentRepository.GetByIdAsync(CancellationToken.None, id);
		if (Department == null)
			throw new AppException(ResponseStatusCode.NotFound.ToDisplayName(), ResponseStatusCode.NotFound.ToValue());

		await _departmentGateRepository.Entities.Where(x => x.DepartmentId == id).ExecuteDeleteAsync();
		await _departmentPersonRepository.Entities.Where(x => x.DepartmentId == id).ExecuteDeleteAsync();
		await _departmentVehicleRepository.Entities.Where(x => x.DepartmentId == id).ExecuteDeleteAsync();
		await _departmentRepository.DeleteAsync(Department, CancellationToken.None);

		return true;
	}
}
