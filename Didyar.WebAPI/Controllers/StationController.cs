using Didyar.Application.Constants;
using Didyar.Application.ExtensionMethods;
using Didyar.Application.Repositories.Tozin;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.DTOs.Tozin.Stations;
using Didyar.Domain.Entities.Tozin;
using Didyar.Domain.Enums;
using Didyar.WebAPI.Attributes;
using Didyar.WebAPI.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Didyar.WebAPI.Controllers;

[Route("[controller]")]
[ApiController]
[JwtAuthorize]
public class StationController : ControllerBase
{
	private readonly IStationRepository _stationRepository;

	public StationController(IStationRepository stationRepository)
	{
		_stationRepository = stationRepository;
	}

	[HttpPost("[action]")]
	public async ValueTask<PaginationResponseDto<StationListDto>> Get(
		StationListRequestDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		var result = await _stationRepository.GetList(model, companyId);

		return result;
	}

	[HttpPost("[action]/{stationId}")]
	public async ValueTask<StationDto> Get(Guid stationId)
	{
		Guid companyId = HttpContext.GetCompanyId();

		var result = await _stationRepository.GetById(stationId, companyId);

		if (result == null)
			throw new AppException(
				"ایستگاه با این مشخصات یافت نشد",
				ResponseStatusCode.NotFound.ToValue());

		return result;
	}

	[HttpGet("[action]")]
	public async Task<List<StationListDto>> GetStations()
	{
		Guid companyId = HttpContext.GetCompanyId();

		var result = await _stationRepository.GetStations(companyId);

		return result;
	}

	[HttpPost("[action]")]
	public async Task<List<ItemListDto>> GetItemList()
	{
		Guid companyId = HttpContext.GetCompanyId();

		var result = await _stationRepository.GetItemList(companyId);

		return result;
	}

	[HttpPost("[action]")]
	public async ValueTask<Guid> Create([FromBody] InsertStationDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		var station = new Station
		{
			Name = model.Name,
			CameraRTSP = model.CameraRTSP,
			Description = model.Description,
			COM = model.COM,
			BaudRate = model.BaudRate,
			DataBits = model.DataBits,
			CompanyId = companyId
		};

		await _stationRepository.AddAsync(
			station,
			CancellationToken.None);

		return station.StationId;
	}

	[HttpPost("[action]")]
	public async ValueTask<Guid> Update([FromBody] UpdateStationDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		Station? station = await _stationRepository.Entities
			.FirstOrDefaultAsync(x =>
				x.StationId == model.StationId &&
				x.CompanyId == companyId);

		if (station == null)
		{
			throw new AppException(
				"ایستگاه با این مشخصات یافت نشد",
				ResponseStatusCode.NotFound.ToValue());
		}

		station.Name = model.Name;
		station.CameraRTSP = model.CameraRTSP;
		station.Description = model.Description;
		station.COM = model.COM;
		station.BaudRate = model.BaudRate;
		station.DataBits = model.DataBits;

		await _stationRepository.UpdateAsync(
			station,
			CancellationToken.None);

		return station.StationId;
	}

	[HttpDelete("[action]/{id}")]
	public async ValueTask<bool> Delete(Guid id)
	{
		Guid companyId = HttpContext.GetCompanyId();

		Station? station = await _stationRepository.Entities
			.FirstOrDefaultAsync(x =>
				x.StationId == id &&
				x.CompanyId == companyId);

		if (station == null)
		{
			throw new AppException(
				ResponseStatusCode.NotFound.ToDisplayName(),
				ResponseStatusCode.NotFound.ToValue());
		}

		await _stationRepository.DeleteAsync(
			station,
			CancellationToken.None);

		return true;
	}
}