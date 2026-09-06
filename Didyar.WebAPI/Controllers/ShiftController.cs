using Didyar.Application.Constants;
using Didyar.Application.ExtensionMethods;
using Didyar.Application.Repositories.System;
using Didyar.Domain.DTOs.Core.Cameras;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.DTOs.System.Shifts;
using Didyar.Domain.Entities.Core;
using Didyar.Domain.Entities.System;
using Didyar.Domain.Enums;
using Didyar.WebAPI.Attributes;
using Didyar.WebAPI.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Didyar.WebAPI.Controllers;

[Route("[controller]")]
[ApiController]
[JwtAuthorize]
public class ShiftController : ControllerBase
{
	private readonly IShiftRepository _shiftRepository;
	private readonly IShiftScheduleRepository _shiftScheduleRepository;

	public ShiftController(IShiftRepository shiftRepository, IShiftScheduleRepository shiftScheduleRepository)
	{
		_shiftRepository = shiftRepository;
		_shiftScheduleRepository = shiftScheduleRepository;
	}

	[HttpPost("[action]")]
	public async ValueTask<PaginationResponseDto<ShiftListDto>> Get(ShiftListRequestDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		var result = await _shiftRepository.GetList(model, companyId);

		return result;
	}

	[HttpPost("[action]/{shiftId}")]
	public async ValueTask<ShiftDto> Get(Guid shiftId)
	{
		var result = await _shiftRepository.GetById(shiftId);

		return result;
	}

	[HttpPost("[action]")]
	public async Task<List<ItemListDto>> GetItemList()
	{
		Guid companyId = HttpContext.GetCompanyId();

		var res = await _shiftRepository.GetItemList(companyId);

		return res;
	}

	[HttpPost("[action]")]
	public async ValueTask<Guid> Create([FromBody] InsertShiftDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		var shift = new Shift
		{
			Name = model.Name,
			CompanyId = companyId,
			Schedules = model.Schedules.Select(x => new ShiftSchedule()
			{
				DayIndex = x.DayIndex,
				FromHour = x.FromHour,
				ToHour = x.ToHour,
			}).ToList()
		};

		await _shiftRepository.AddAsync(shift, CancellationToken.None);

		return shift.ShiftId;
	}

	[HttpPost("[action]")]
	public async ValueTask<Guid> Update([FromBody] UpdateShiftDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		Shift? shift = await _shiftRepository.Entities.FirstOrDefaultAsync(x => x.ShiftId == model.ShiftId);

		if (shift == null)
		{
			throw new AppException("شیفت با این مشخصات یافت نشد", ResponseStatusCode.NotFound.ToValue());
		}

		shift.Name = model.Name;

		await _shiftScheduleRepository.Entities.Where(x => x.ShiftId == model.ShiftId).ExecuteDeleteAsync();
		shift.Schedules = model.Schedules.Select(x => new ShiftSchedule()
		{
			DayIndex = x.DayIndex,
			FromHour = x.FromHour,
			ToHour = x.ToHour,
		}).ToList();

		await _shiftRepository.UpdateAsync(shift, default);

		return shift.ShiftId;
	}

	[HttpDelete("[action]/{id}")]
	public async ValueTask<bool> Delete(Guid id)
	{
		var shift = await _shiftRepository.GetByIdAsync(CancellationToken.None, id);
		if (shift == null)
			throw new AppException(ResponseStatusCode.NotFound.ToDisplayName(), ResponseStatusCode.NotFound.ToValue());

		await _shiftRepository.DeleteAsync(shift, CancellationToken.None);

		return true;
	}
}
