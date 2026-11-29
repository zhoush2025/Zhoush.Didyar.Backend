using Didyar.Application.Constants;
using Didyar.Application.ExtensionMethods;
using Didyar.Application.Repositories.Tozin;
using Didyar.Domain.DTOs.Tozin.VehicleTypes;
using Didyar.Domain.Enums;
using Didyar.WebAPI.Attributes;
using Didyar.WebAPI.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Didyar.WebAPI.Controllers;

[Route("[controller]")]
[ApiController]
[JwtAuthorize]
public class VehicleTypeController : ControllerBase
{
	private readonly IVehicleTypeRepository _vehicleTypeRepository;

	public VehicleTypeController(
		IVehicleTypeRepository vehicleTypeRepository)
	{
		_vehicleTypeRepository = vehicleTypeRepository;
	}

	[HttpPost("[action]")]
	public async Task<IActionResult> Get(
		[FromBody] VehicleTypeListRequestDto model)
	{
		var companyId = HttpContext.GetCompanyId();

		var result = await _vehicleTypeRepository.GetList(model, companyId);

		return Ok(result);
	}

	[HttpPost("[action]/{vehicleTypeId}")]
	public async Task<IActionResult> Get(Guid vehicleTypeId)
	{
		var companyId = HttpContext.GetCompanyId();

		var result = await _vehicleTypeRepository.GetById(
			vehicleTypeId, companyId);

		if (result == null)
			throw new AppException(
				"نوع خودرو با این مشخصات یافت نشد",
				ResponseStatusCode.NotFound.ToValue());

		return Ok(result);
	}

	[HttpGet("[action]")]
	public async Task<IActionResult> GetVehicleTypes()
	{
		var companyId = HttpContext.GetCompanyId();

		var result = await _vehicleTypeRepository.GetVehicleTypes(companyId);

		return Ok(result);
	}

	[HttpPost("[action]")]
	public async Task<IActionResult> GetItemList()
	{
		var companyId = HttpContext.GetCompanyId();

		var result = await _vehicleTypeRepository.GetItemList(companyId);

		return Ok(result);
	}

	[HttpPost("[action]")]
	public async Task<IActionResult> Create(
		[FromBody] InsertVehicleTypeDto model)
	{
		var companyId = HttpContext.GetCompanyId();

		var vehicleType = new Domain.Entities.Tozin.VehicleType
		{
			VehicleTypeId = Guid.NewGuid(),
			Title = model.Title?.Trim(),
			TozinPrice = model.TozinPrice,
			CompanyId = companyId
		};

		await _vehicleTypeRepository.AddAsync(vehicleType, default);

		return Ok(vehicleType.VehicleTypeId);
	}

	[HttpPost("[action]")]
	public async Task<IActionResult> Update(
		[FromBody] UpdateVehicleTypeDto model)
	{
		var companyId = HttpContext.GetCompanyId();

		var vehicleType = await _vehicleTypeRepository.Entities
			.FirstOrDefaultAsync(x =>
				x.VehicleTypeId == model.VehicleTypeId &&
				x.CompanyId == companyId);

		if (vehicleType == null)
			throw new AppException(
				"نوع خودرو با این مشخصات یافت نشد",
				ResponseStatusCode.NotFound.ToValue());

		vehicleType.Title = model.Title?.Trim();
		vehicleType.TozinPrice = model.TozinPrice;

		await _vehicleTypeRepository.UpdateAsync(vehicleType, default);

		return Ok();
	}

	[HttpDelete("[action]/{id}")]
	public async Task<IActionResult> Delete(Guid id)
	{
		var companyId = HttpContext.GetCompanyId();

		var vehicleType = await _vehicleTypeRepository.Entities
			.FirstOrDefaultAsync(x =>
				x.VehicleTypeId == id &&
				x.CompanyId == companyId);

		if (vehicleType == null)
			throw new AppException(
				"نوع خودرو با این مشخصات یافت نشد",
				ResponseStatusCode.NotFound.ToValue());

		await _vehicleTypeRepository.DeleteAsync(vehicleType, default);

		return Ok();
	}
}
