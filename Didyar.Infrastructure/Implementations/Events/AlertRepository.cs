using Didyar.Application.Constants;
using Didyar.Application.ExtensionMethods;
using Didyar.Application.Repositories.Events;
using Didyar.Domain.DTOs.Core.Cameras;
using Didyar.Domain.DTOs.Events.Alerts;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.Entities.Events;
using Didyar.Domain.Enums;
using Didyar.Infrastructure.Context;
using Didyar.Infrastructure.Helpers;
using Microsoft.EntityFrameworkCore;

namespace Didyar.Infrastructure.Implementations.Events;

public class AlertRepository : BaseRepository<Alert>, IAlertRepository
{
	private readonly DatabaseContext _context;
	public AlertRepository(DatabaseContext context) : base(context)
	{
		_context = context;
	}

	public async ValueTask<AlertDto> GetById(Guid alertId)
	{
		var alert = await _context.Alerts
			.Include(x => x.Persons)
			.Include(x => x.NotificationTypes)
			.Include(x => x.Details)
			.ThenInclude(x => x.Gates)
			.Include(x => x.Schedules)
			.Where(x => x.AlertId == alertId)
			.FirstOrDefaultAsync();

		var res = new AlertDto()
		{
			AlertId = alert.AlertId,
			Title = alert.Title,
			Description = alert.Description,
			PersonIds = alert.Persons.Select(x => x.PersonId ?? Guid.Empty).ToList(),
			NotificationTypes = alert.NotificationTypes.Select(x => x.NotificationType).ToList(),
			SmsTemplateId = alert.SmsTemplateId,
			WeekSchedules = alert.Schedules.Where(x => x.DayOfWeek != null).Select(x => new AlertWeekScheduleDto()
			{
				DayOfWeek = x.DayOfWeek ?? 0,
				FromHour = x.FromHour ?? "",
				ToHour = x.ToHour ?? ""
			}).ToList(),
			CustomSchedules = alert.Schedules.Where(x => x.FromDate != null && x.ToDate != null).Select(x => new AlertCustomScheduleDto()
			{
				DateFrom = x.FromDate != null ? x.FromDate!.ToString().ToPersianDate() : "",
				DateTo = x.ToDate != null ? x.ToDate!.ToString().ToPersianDate() : "",
				FromHour = x.FromHour,
				ToHour = x.ToHour
			}).ToList(),
			Details = alert.Details
				.GroupBy(x => new
				{
					x.ItemType,
					x.AlertType,
					x.Threshold,
					x.ThresholdOperator,
					x.Gates
				})
				.Select(x => new AlertDetailDto()
				{
					ItemType = x.Key.ItemType,
					ItemIds = x.Where(d => d.ItemId != null)
							   .Select(d => d.ItemId!)
							   .ToList(),
					AlertType = x.Key.AlertType,
					Threshold = x.Key.Threshold,
					ThresholdOperator = x.Key.ThresholdOperator,
					GateIds = x.Key.Gates?.Select(x => x.GateId).ToList() ?? new List<Guid>()
				})
				.ToList()
		};

		return res;
	}

	public async ValueTask<List<ItemListDto>> GetItemList(Guid companyId, Guid userId)
	{
		var user = await _context.Users.FindAsync(userId);

		if (user == null)
			throw new ApplicationException();

		var powerUserSetting = await _context.Settings.FirstOrDefaultAsync(x => x.Key == SettingKeys.PowerUserId);
		bool isPowerUser = userId == Guid.Parse(powerUserSetting!.Value);

		var result = await _context.Alerts
			.Include(x => x.Persons)
			.Where(x => x.CompanyId == companyId &&
				(x.Persons.Any(y => y.PersonId == user.PersonId) || isPowerUser == true)
			)
			.Select(x => new ItemListDto()
			{
				Id = x.AlertId,
				Text = x.Title ?? "---"
			}).ToListAsync();

		return result;
	}

	public async ValueTask<PaginationResponseDto<AlertListDto>> GetList(AlertListRequestDto model, Guid companyId)
	{
		var query = _context.Alerts
						.Where(x => x.CompanyId == companyId && x.ApplicationType == model.ApplicationType)
						.Include(x => x.Persons)
						.ThenInclude(x => x.Person)
						.Include(x => x.NotificationTypes)
						.Include (x => x.Details)
						.ThenInclude(x => x.Gates)
						.ThenInclude(x => x.Gate)
						.Include(x => x.Schedules)
						.AsQueryable();

		var paginationRequest = new PaginationRequestDto()
		{
			PageIndex = model.PageIndex,
			PageSize = model.PageSize,
		};

		var paginationResponse = await PaginationHelper.PaginateAsync(query, paginationRequest, CancellationToken.None);

		var data = paginationResponse.Data;

		var resultData = new List<AlertListDto>();

		foreach (var item in data) 
		{
			var alertListDto = new AlertListDto()
			{
				AlertId = item.AlertId,
				Title = item.Title,
				Description = item.Description,
				PersonNames = string.Join(" , ", item.Persons.Select(x => x.RecipientType == Domain.Enums.AlertRecipientType.Person ? x.Person.FirstName + " " + x.Person.LastName : x.RecipientType.ToDisplayName()).ToList()),
				NotificationTypes = string.Join(" , ", item.NotificationTypes.Select(x => x.NotificationType.ToDisplayName()).ToList()),
				Details = new List<AlertListDetailDto>()
			};

			var details = item.Details
				.GroupBy(x => new
				{
					x.ItemType,
					x.AlertType,
					x.Threshold,
					x.ThresholdOperator,
					x.Gates
				})
				.Select(x => new
				{
					ItemType = x.Key.ItemType,
					ItemIds = x.Where(d => d.ItemId != null)
							   .Select(d => d.ItemId!)
							   .ToList(),
					AlertType = x.Key.AlertType,
					Threshold = x.Key.Threshold,
					ThresholdOperator = x.Key.ThresholdOperator,
					Gates = x.Key.Gates
				})
				.ToList();

			foreach (var detail in details)
			{
				string items = string.Empty;

				switch (detail.ItemType)
				{
					case Domain.Enums.AlertItemType.Group:
						var groups = await _context.Groups
							.Where(x => detail.ItemIds.Contains(x.GroupId.ToString())).Select(x => x.Name).ToListAsync();

						items = string.Join(',', groups);
						break;
					case Domain.Enums.AlertItemType.Vehicle:
						var vehicles = await _context.Vehicles
							.Where(x => detail.ItemIds.Contains(x.VehicleId.ToString())).Select(x => x.Driver.FirstName + " " + x.Driver.LastName).ToListAsync();

						items = string.Join(',', vehicles);
						break;
					case Domain.Enums.AlertItemType.VehicleType:
						var vehicleTypes = await _context.BasicDatas
							.Where(x => detail.ItemIds.Contains(x.BasicDataId.ToString())).Select(x => x.Text).ToListAsync();

						items = string.Join(',', vehicleTypes);
						break;
					case Domain.Enums.AlertItemType.VehicleCategory:
						var vehicleCategories = detail.ItemIds
							.Select(x => (VehicleType)int.Parse(x))
							.Select(x => x.ToDisplayName())
							.ToList();

						items = string.Join(',', vehicleCategories);
						break;
					case Domain.Enums.AlertItemType.PlaqueType:
						var plaqueTypes = await _context.PlaqueTypes
							.Where(x => detail.ItemIds.Contains(x.PlaqueTypeId.ToString())).Select(x => x.Name).ToListAsync();

						items = string.Join(',', plaqueTypes);
						break;
					case Domain.Enums.AlertItemType.Person:
						var persons = await _context.Persons
							.Where(x => detail.ItemIds.Contains(x.PersonId.ToString())).Select(x => x.FirstName + " " + x.LastName).ToListAsync();

						items = string.Join(',', persons);
						break;
				}

				string alertType = detail.AlertType.ToDisplayName();

				if (detail.AlertType == Domain.Enums.AlertType.TrafficCount)
				{
					alertType += $"(بیشتر از {detail.Threshold})";
				}
				else if (detail.AlertType == Domain.Enums.AlertType.StayMinute) 
				{
					alertType += $"(${detail.ThresholdOperator?.ToDisplayName()} {detail.Threshold})";
				}

				string gateNames = string.Join(" , ", detail.Gates?.Select(x => x.Gate.Name).ToList() ?? new List<string>());

				alertListDto.Details.Add(new AlertListDetailDto()
				{
					AlertType = detail.AlertType.ToDisplayName(),
					Items = items,
					ItemType = detail.ItemType.ToDisplayName(),
					GateNames = gateNames
				});
			}

			resultData.Add(alertListDto);
		}

		var res = new PaginationResponseDto<AlertListDto>
		{
			Data = resultData,
			TotalCount = paginationResponse.TotalCount,
			TotalPageCount = paginationResponse.TotalPageCount
		};

		return res;
	}
}
