using Didyar.Application.Constants;
using Didyar.Application.ExtensionMethods;
using Didyar.Application.Repositories.Events;
using Didyar.Domain.DTOs.Core.Cameras;
using Didyar.Domain.DTOs.Events.Alerts;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.Entities.Core;
using Didyar.Domain.Entities.Events;
using Didyar.Domain.Enums;
using Didyar.WebAPI.Attributes;
using Didyar.WebAPI.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Didyar.WebAPI.Controllers;

[Route("[controller]")]
[ApiController]
//[JwtAuthorize]
public class AlertController : ControllerBase
{
	private readonly IAlertRepository _alertRepository;
	private readonly IAlertPersonRepository _alertPersonRepository;
	private readonly IAlertNotificationTypeRepository _alertNotificationTypeRepository;
	private readonly IAlertDetailRepository _alertDetailRepository;
	private readonly IAlertScheduleRepository _alertScheduleRepository;
	private readonly IAlertDetailGateRepository _alertDetailGateRepository;

	public AlertController(IAlertRepository alertRepository, IAlertPersonRepository alertPersonRepository, IAlertNotificationTypeRepository alertNotificationTypeRepository, IAlertDetailRepository alertDetailRepository, IAlertScheduleRepository alertScheduleRepository, IAlertDetailGateRepository alertDetailGateRepository)
	{
		_alertRepository = alertRepository;
		_alertPersonRepository = alertPersonRepository;
		_alertNotificationTypeRepository = alertNotificationTypeRepository;
		_alertDetailRepository = alertDetailRepository;
		_alertScheduleRepository = alertScheduleRepository;
		_alertDetailGateRepository = alertDetailGateRepository;
	}

	[HttpPost("[action]")]
	public async ValueTask<PaginationResponseDto<AlertListDto>> Get(AlertListRequestDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		var result = await _alertRepository.GetList(model, companyId);

		return result;
	}

	[HttpPost("[action]/{alertId}")]
	public async ValueTask<AlertDto> Get(Guid alertId)
	{
		var result = await _alertRepository.GetById(alertId);

		return result;
	}

	[HttpPost("[action]")]
	public async Task<List<ItemListDto>> GetItemList()
	{
		Guid companyId = HttpContext.GetCompanyId();
		Guid userId = HttpContext.GetUserId();

		var res = await _alertRepository.GetItemList(companyId, userId);

		return res;
	}

	[HttpPost("[action]")]
	public async ValueTask<Guid> Create([FromBody] InsertAlertDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		Alert alert = new Alert()
		{
			Title = model.Title,
			Description = model.Description,
			ApplicationType = model.ApplicationType,
			SmsTemplateId = model.SmsTemplateId,
			CompanyId = companyId,
		};

		alert.Persons = model.PersonIds.Select(x => new AlertPerson()
		{
			PersonId = x == Guid.Empty ? null : x,
			RecipientType = x == Guid.Empty ? AlertRecipientType.VehicleDriver : AlertRecipientType.Person
		}).ToList();

		alert.NotificationTypes = model.NotificationTypes.Select(x => new AlertNotificationType()
		{
			NotificationType = x,
		}).ToList();

		alert.Details = model.Details
			.SelectMany(detail =>
				(detail.ItemIds?.Any() == true
					? detail.ItemIds.Select(x => (string?)x)
					: new[] { (string?)null })
				.Select(itemId => new AlertDetail
				{
					ItemType = detail.ItemType,
					ItemId = itemId,
					AlertType = detail.AlertType,
					Threshold = detail.Threshold,
					ThresholdOperator = detail.ThresholdOperator,
					Gates = detail.GateIds.Select(x => new AlertDetailGate()
					{
						GateId = x,
					}).ToList(),
				}))
			.ToList();

		alert.Schedules = new List<AlertSchedule>();

		alert.Schedules.AddRange(model.WeekSchedules.Select(x => new AlertSchedule()
		{
			DayOfWeek = x.DayOfWeek,
			FromHour = x.FromHour,
			ToHour = x.ToHour,
		}).ToList());

		alert.Schedules.AddRange(model.CustomSchedules.Select(x => new AlertSchedule()
		{
			FromDate = x.DateFrom.ToGregorianDateTime(),
			ToDate = x.DateTo.ToGregorianDateTime(),
			FromHour = x.FromHour,
			ToHour = x.ToHour,
		}).ToList());

		await _alertRepository.AddAsync(alert, default);

		return alert.AlertId;
	}

	[HttpPost("[action]")]
	public async ValueTask<Guid> Update([FromBody] UpdateAlertDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		Alert? alert = await _alertRepository.GetByIdAsync(default, model.AlertId);

		if (alert == null)
		{
			throw new AppException("هشدار با این مشخصات یافت نشد", ResponseStatusCode.NotFound.ToValue());
		}

		alert.Title = model.Title;
		alert.Description = model.Description;
		alert.SmsTemplateId = model.SmsTemplateId;


		await _alertPersonRepository.Entities.Where(x => x.AlertId == model.AlertId).ExecuteDeleteAsync();
		alert.Persons = model.PersonIds.Select(x => new AlertPerson()
		{
			PersonId = x == Guid.Empty ? null : x,
			RecipientType = x == Guid.Empty ? AlertRecipientType.VehicleDriver : AlertRecipientType.Person
		}).ToList();

		await _alertNotificationTypeRepository.Entities.Where(x => x.AlertId == model.AlertId).ExecuteDeleteAsync();
		alert.NotificationTypes = model.NotificationTypes.Select(x => new AlertNotificationType()
		{
			NotificationType = x,
		}).ToList();

		await _alertDetailGateRepository.Entities.Where(x => x.AlertDetail.AlertId == model.AlertId).ExecuteDeleteAsync();
		await _alertDetailRepository.Entities.Where(x => x.AlertId == model.AlertId).ExecuteDeleteAsync();
		alert.Details = model.Details
			.SelectMany(detail =>
				(detail.ItemIds?.Any() == true
					? detail.ItemIds.Select(x => (string?)x)
					: new[] { (string?)null })
				.Select(itemId => new AlertDetail
				{
					ItemType = detail.ItemType,
					ItemId = itemId,
					AlertType = detail.AlertType,
					Threshold = detail.Threshold,
					ThresholdOperator = detail.ThresholdOperator,
					Gates = detail.GateIds.Select(x => new AlertDetailGate()
					{
						GateId = x,
					}).ToList(),
				}))
			.ToList();

		await _alertScheduleRepository.Entities.Where(x => x.AlertId == model.AlertId).ExecuteDeleteAsync();
		alert.Schedules = new List<AlertSchedule>();

		alert.Schedules.AddRange(model.WeekSchedules.Select(x => new AlertSchedule()
		{
			DayOfWeek = x.DayOfWeek,
			FromHour = x.FromHour,
			ToHour = x.ToHour,
		}).ToList());

		alert.Schedules.AddRange(model.CustomSchedules.Select(x => new AlertSchedule()
		{
			FromDate = x.DateFrom.ToGregorianDateTime(),
			ToDate = x.DateTo.ToGregorianDateTime(),
			FromHour = x.FromHour,
			ToHour = x.ToHour,
		}).ToList());

		await _alertRepository.UpdateAsync(alert, CancellationToken.None);

		return alert.AlertId;
	}

	[HttpDelete("[action]/{id}")]
	public async ValueTask<bool> Delete(Guid id)
	{
		var alert = await _alertRepository.GetByIdAsync(CancellationToken.None, id);
		if (alert == null)
			throw new AppException(ResponseStatusCode.NotFound.ToDisplayName(), ResponseStatusCode.NotFound.ToValue());

		await _alertPersonRepository.Entities.Where(x => x.AlertId == id).ExecuteDeleteAsync();
		await _alertNotificationTypeRepository.Entities.Where(x => x.AlertId == id).ExecuteDeleteAsync();
		await _alertScheduleRepository.Entities.Where(x => x.AlertId == id).ExecuteDeleteAsync();
		await _alertDetailGateRepository.Entities.Where(x => x.AlertDetail.AlertId == id).ExecuteDeleteAsync();
		await _alertDetailRepository.Entities.Where(x => x.AlertId == id).ExecuteDeleteAsync();

		await _alertRepository.DeleteAsync(alert, default);

		return true;
	}
}
