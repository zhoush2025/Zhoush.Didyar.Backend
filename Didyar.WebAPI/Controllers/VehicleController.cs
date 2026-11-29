using Didyar.Application.Constants;
using Didyar.Application.ExtensionMethods;
using Didyar.Application.Repositories.Core;
using Didyar.Application.Repositories.Identitty;
using Didyar.Application.Repositories.System;
using Didyar.Domain.DTOs.Core.Vehicles;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.Entities.Core;
using Didyar.Domain.Entities.Identity;
using Didyar.Domain.Entities.System;
using Didyar.Domain.Enums;
using Didyar.Infrastructure.Implementations.Core;
using Didyar.Infrastructure.Implementations.System;
using Didyar.WebAPI.Attributes;
using Didyar.WebAPI.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Didyar.WebAPI.Controllers;

[Route("[controller]")]
[ApiController]
[JwtAuthorize]
public class VehicleController : ControllerBase
{
	private readonly IVehicleRepository _vehicleRepository;
	private readonly IBasicDataRepository _basicDataRepository;
	private readonly IPersonRepository _personRepository;
	private readonly IDepartmentVehicleRepository _departmentVehicleRepository;

	public VehicleController(IVehicleRepository vehicleRepository, IBasicDataRepository basicDataRepository, IPersonRepository personRepository, IDepartmentVehicleRepository departmentVehicleRepository)
	{
		_vehicleRepository = vehicleRepository;
		_basicDataRepository = basicDataRepository;
		_personRepository = personRepository;
		_departmentVehicleRepository = departmentVehicleRepository;
	}

	[HttpPost("[action]")]
	public async ValueTask<PaginationResponseDto<VehicleListDto>> Get(VehicleListRequestDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();
		Guid userId = HttpContext.GetUserId();
		var groupIds = HttpContext.GetGroupIds();

		var result = await _vehicleRepository.GetList(model, companyId, userId);

		return result;
	}

	[HttpPost("[action]/{vehicleId}")]
	public async ValueTask<VehicleDto> Get(Guid vehicleId)
	{
		var result = await _vehicleRepository.GetById(vehicleId);

		return result;
	}

	[HttpPost("[action]")]
	public async Task<List<VehicleItemListDto>> GetItemList()
	{
		Guid companyId = HttpContext.GetCompanyId();
	    Guid userId = HttpContext.GetUserId();

		var res = await _vehicleRepository.GetItemList(companyId, userId);

		return res;
	}

	[HttpPost("[action]")]
	public async ValueTask<Guid> Create([FromBody] InsertVehicleDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		if(model.VehicleTypeId == null && model.VehicleTypeInfo != null)
		{
			var basicDataTypeId = await _basicDataRepository.GetBasicDataTypeId(model.VehicleTypeInfo.GroupKey);
			var basicData = new BasicData()
			{
				Text = model.VehicleTypeInfo.Text,
				BasicDataTypeId = basicDataTypeId,
				CompanyId = companyId,
				Code = "",
			};

			await _basicDataRepository.AddAsync(basicData, default);

			model.VehicleTypeId = basicData.BasicDataId;
		}

		if(model.DriverId == null && model.DriverInfo != null)
		{
			Person person = new Person()
			{
				CompanyId = companyId,
				FirstName = model.DriverInfo.FirstName,
				LastName = model.DriverInfo.LastName,
				NationalCode = model.DriverInfo.NationalCode,
				PhoneNumber = model.DriverInfo.PhoneNumber,
			};

			await _personRepository.AddAsync(person, default);

			model.DriverId = person.PersonId;
		}

		var vehicle = new Vehicle
		{
			CompanyId = companyId,
			VehicleTypeId = model.VehicleTypeId,
			DriverId = model.DriverId,
			P1 = model.P1,
			P2 = model.P2,
			P3 = model.P3,
			P4 = model.P4,
		};

		await _vehicleRepository.AddAsync(vehicle, CancellationToken.None);

		var departmentVehicles = model.DepartmentIds.Select(x => new DepartmentVehicle()
		{
			VehicleId = vehicle.VehicleId,
			DepartmentId = x
		}).ToList();
		await _departmentVehicleRepository.AddRangeAsync(departmentVehicles, default);

		return vehicle.VehicleId;
	}

	[HttpPost("[action]")]
	public async ValueTask<Guid> Update([FromBody] UpdateVehicleDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		Vehicle? vehicle = await _vehicleRepository.GetByIdAsync(CancellationToken.None, model.VehicleId);

		if (vehicle == null)
		{
			throw new AppException("وسیله نقلیه با این مشخصات یافت نشد", ResponseStatusCode.NotFound.ToValue());
		}

		if (model.VehicleTypeId == null && model.VehicleTypeInfo != null)
		{
			var basicDataTypeId = await _basicDataRepository.GetBasicDataTypeId(model.VehicleTypeInfo.GroupKey);
			var basicData = new BasicData()
			{
				Text = model.VehicleTypeInfo.Text,
				BasicDataTypeId = basicDataTypeId,
				CompanyId = companyId,
				Code = "",
			};

			await _basicDataRepository.AddAsync(basicData, default);

			model.VehicleTypeId = basicData.BasicDataId;
		}

		if (model.DriverId == null && model.DriverInfo != null)
		{
			Person person = new Person()
			{
				CompanyId = companyId,
				FirstName = model.DriverInfo.FirstName,
				LastName = model.DriverInfo.LastName,
				NationalCode = model.DriverInfo.NationalCode,
				PhoneNumber = model.DriverInfo.PhoneNumber,
			};

			await _personRepository.AddAsync(person, default);

			model.DriverId = person.PersonId;
		}

		vehicle.P1 = model.P1;
		vehicle.P2 = model.P2;
		vehicle.P3 = model.P3;
		vehicle.P4 = model.P4;
		vehicle.DriverId = model.DriverId;
		vehicle.VehicleTypeId = model.VehicleTypeId;

		await _vehicleRepository.UpdateAsync(vehicle, CancellationToken.None, clearChangeTracker: false);

		await _departmentVehicleRepository.Entities.Where(x => x.VehicleId == model.VehicleId).ExecuteDeleteAsync();
		var departmentVehicles = model.DepartmentIds.Select(x => new DepartmentVehicle()
		{
			VehicleId = vehicle.VehicleId,
			DepartmentId = x
		}).ToList();
		await _departmentVehicleRepository.AddRangeAsync(departmentVehicles, default);

		return companyId;
	}

	[HttpDelete("[action]/{id}")]
	public async ValueTask<bool> Delete(Guid id)
	{
		var vehicle = await _vehicleRepository.GetByIdAsync(CancellationToken.None, id);
		if (vehicle == null)
			throw new AppException(ResponseStatusCode.NotFound.ToDisplayName(), ResponseStatusCode.NotFound.ToValue());

		await _vehicleRepository.DeleteAsync(vehicle, CancellationToken.None);

		return true;
	}
}
