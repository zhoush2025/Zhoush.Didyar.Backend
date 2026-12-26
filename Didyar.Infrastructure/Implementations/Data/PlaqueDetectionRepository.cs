using Dapper;
using Didyar.Application.Common.Interfaces;
using Didyar.Application.ExtensionMethods;
using Didyar.Application.Repositories.Data;
using Didyar.Application.Services.Interfaces;
using Didyar.Application.Utils;
using Didyar.Domain.DTOs.Core.Cameras;
using Didyar.Domain.DTOs.Data.PlaqueDetections;
using Didyar.Domain.DTOs.Events.Alerts;
using Didyar.Domain.DTOs.Reports.FaceRecognition;
using Didyar.Domain.DTOs.Reports.PlaqueDetection;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.Entities.Data;
using Didyar.Domain.Enums;
using Didyar.Infrastructure.Context;
using Didyar.Infrastructure.Helpers;
using IPE.SmsIrClient.Models.Requests;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Didyar.Infrastructure.Implementations.Data;

public class PlaqueDetectionRepository : BaseRepository<PlaqueDetection>, IPlaqueDetectionRepository
{
	private readonly DatabaseContext _context;
	private readonly ICurrentUser _currentUser;
	private readonly IDetectionEventRepository _detectionEventRepository;
	private readonly ISmsService _smsService;
	private readonly ITelegramService _telegramService;
	private readonly IBaleService _baleService;
	private readonly ISignalRService _signalRService;

	public PlaqueDetectionRepository(DatabaseContext context, ICurrentUser currentUser, IDetectionEventRepository detectionEventRepository, ISmsService smsService, ITelegramService telegramService, IBaleService baleService, ISignalRService signalRService) : base(context)
	{
		_context = context;
		_currentUser = currentUser;
		_detectionEventRepository = detectionEventRepository;
		_smsService = smsService;
		_telegramService = telegramService;
		_baleService = baleService;
		_signalRService = signalRService;
	}

	public async ValueTask<bool> CheckDuplicate(Guid cameraId, DateTime dateTime)
	{
		var result = await _context.PlaqueDetections
			.AnyAsync(x => x.CameraId == cameraId && x.DateTime == dateTime);

		return result;
	}

	public async ValueTask<List<PlaqueItemListDto>> GetItemList(PlaqueItemListRequestDto model, Guid companyId)
	{
		DateTime? fromDate = model.FromDate.ToGregorianDateTime();
		DateTime? toDate = model.ToDate.ToGregorianDateTime();

		using var connection = new SqlConnection(_context.Database.GetConnectionString());

		string groupIds = _currentUser.GroupIds != null ? string.Join(',', _currentUser.GroupIds) : string.Empty;

		var procedureParameters = new
		{
			DatetimeStart = fromDate,
			DatetimeEnd = toDate,
			CompanyId = _currentUser.CompanyId,
			UserId = _currentUser.UserId,
			groupIds = groupIds
		};

		DynamicParameters parameters = new DynamicParameters();
		parameters.AddDynamicParams(procedureParameters);

		var result = await connection.QueryAsync<PlaqueItemListDto>("[Core].[GetDetectedPlaquesItemList]", param: parameters, commandType: CommandType.StoredProcedure);

		return result.ToList();
	}

	public async ValueTask<PaginationResponseDto<PlaqueDetectionListDto>> GetList(PlaqueDetectionListRequestDto model, Guid companyId)
	{
		//DateTime? fromDate = model.FromDate.ToGregorianDateTime();
		//DateTime? toDate = model.ToDate.ToGregorianDateTime();

		using var connection = new SqlConnection(_context.Database.GetConnectionString());

		string? gateIds = string.Join(",", model?.GateIds ?? new List<Guid>());
		string? cameraIds = string.Join(",", model?.CameraIds ?? new List<Guid>());
		string? plaqueTypeIds = string.Join(",", model?.PlaqueTypeIds ?? new List<Guid>());
		string? provinceIds = string.Join(",", model?.ProvinceIds ?? new List<Guid>());
		string? vehicleIds = string.Join(",", model?.VehicleIds ?? new List<Guid>());
		string? departmentIds = string.Join(",", model?.DepartmentIds ?? new List<Guid>());
		string? vehicleCategoryIds = string.Join(",", model?.VehicleCategoryIds ?? new List<int>());

		string? p1 = model.P1;
		string? p2 = model.P2;
		string? p3 = model.P3;
		string? p4 = model.P4;

		string groupIds = _currentUser.GroupIds != null ? string.Join(',', _currentUser.GroupIds) : string.Empty;

		var procedureParameters = new
		{
			DatetimeStart = model.FromDate,
			DatetimeEnd = model.ToDate,
			CompanyId = companyId,
			GateIds = string.IsNullOrEmpty(gateIds) ? null : gateIds,
			CameraIds = string.IsNullOrEmpty(cameraIds) ? null : cameraIds,
			P1 = p1,
			P2 = p2,
			P3 = p3,
			P4 = p4,
			ProvinceIds = string.IsNullOrEmpty(provinceIds) ? null : provinceIds,
			PlaqueTypeIds = string.IsNullOrEmpty(plaqueTypeIds) ? null : plaqueTypeIds,
			MaximumDifferenceCount = model!.MaximumDifferenceCount,
			model!.PageIndex,
			model!.PageSize,
			model!.PlaqueFilter,
			model.TrafficCount,
			UserId = _currentUser.UserId,
			GroupIds = groupIds,
			VehicleIds = vehicleIds,
			ShowDeleted = model!.ShowDeleted,
			VehicleCategoryIds = vehicleCategoryIds,
			DepartmentIds = departmentIds
			//model!.RuleType,
			//model.LastSeenDate
		};

		DynamicParameters parameters = new DynamicParameters();
		parameters.AddDynamicParams(procedureParameters);

		var res = await connection.QueryAsync<PlaqueDetectionListDto>("[Report].[GetPlaqueDetection]", param: parameters, commandType: CommandType.StoredProcedure);
		int totalCount = 0;
		if (res != null)
		{
			var firstItem = res.FirstOrDefault();
			totalCount = firstItem?.TotalCount ?? 0;
		}

		if(res!= null)
		{
			foreach (var item in res) 
			{
				item.VehicleTypeStr = item.VehicleType != null ? item.VehicleType.ToDisplayName() : "";
			}
		}

		return new PaginationResponseDto<PlaqueDetectionListDto>
		{
			Data = res?.ToList() ?? new List<PlaqueDetectionListDto>(),
			TotalCount = totalCount,
			TotalPageCount = totalCount / model.PageSize,
		};
	}

	public async ValueTask<PlaqueDetectionDashboardDto> GetPlaqueDetectionDashboard(PlaqueDetectionDashboardRequestDto model, Guid companyId)
	{
		using var connection = new SqlConnection(
		_context.Database.GetConnectionString());

		var parameters = new DynamicParameters();

		parameters.Add("@StartDate", model.StartDate, DbType.DateTime);
		parameters.Add("@EndDate", model.EndDate, DbType.DateTime);
		parameters.Add("@CompanyId", companyId, DbType.Guid);

		using var result = await connection.QueryMultipleAsync(
			"[Report].[GetPlaqueDetectionDashboardData]",
			parameters,
			commandType: CommandType.StoredProcedure
		);

		var response = new PlaqueDetectionDashboardDto
		{
			Summary = await result.ReadSingleAsync<PlaqueDetectionDashboardSummaryDto>(),

			HourlyTraffic = (await result.ReadAsync<PlaqueDetectionHourlyDto>()).ToList(),

			VehicleTypes = (await result.ReadAsync<PlaqueDetectionVehicleTypeDto>()).ToList(),

			DailyTraffic = (await result.ReadAsync<PlaqueDetectionDailyDto>()).ToList(),

			PlaqueTypes = (await result.ReadAsync<PlaqueDetectionPlaqueTypeDto>()).ToList(),

			Groups = (await result.ReadAsync<PlaqueDetectionGroupDto>()).ToList(),

			GroupHourlyTraffic = (await result.ReadAsync<PlaqueDetectionGroupHourlyDto>()).ToList(),

			Heatmap = (await result.ReadAsync<PlaqueDetectionHeatmapDto>()).ToList(),

			TopPlates = (await result.ReadAsync<PlaqueDetectionTopPlateDto>()).ToList(),

			Gates = (await result.ReadAsync<PlaqueDetectionGateDto>()).ToList(),

			Alerts = (await result.ReadAsync<PlaqueDetectionAlertDto>()).ToList(),

			Provinces = (await result.ReadAsync<PlaqueDetectionProvinceDto>()).ToList()
		};

		return response;
	}

	public async ValueTask<List<PlaqueHistoryListDto>> GetPlaqueHistory(PlaqueHistoryListRequestDto model)
	{
		DateTime? fromDate = model.FromDate.ToGregorianDateTime();
		DateTime? toDate = model.ToDate.ToGregorianDateTime();

		using var connection = new SqlConnection(_context.Database.GetConnectionString());

		var procedureParameters = new
		{
			DatetimeStart = fromDate,
			DatetimeEnd = toDate,
			model.P1,
			model.P2,
			model.P3,
			model.P4
		};

		DynamicParameters parameters = new DynamicParameters();
		parameters.AddDynamicParams(procedureParameters);

		var res = await connection.QueryAsync<PlaqueHistoryListDto>("[Report].[GetPlaqueHistory]", param: parameters, commandType: CommandType.StoredProcedure);
		
		return res.ToList() ?? new List<PlaqueHistoryListDto>();
	}

	public async ValueTask<Tuple<int, List<PlaqueMovementDto>>> GetPlaqueMovements(GetPlaqueMovementRequestDto model, Guid companyId)
	{
		string connectionString = _context.Database.GetConnectionString()!;
		using var connection = new SqlConnection(connectionString);

		string gateIds = (model.GateIds != null && model.GateIds.Count > 0 ? string.Join(',', model.GateIds) : "");
		string shiftIds = (model.ShiftIds != null && model.ShiftIds.Count > 0 ? string.Join(',', model.ShiftIds) : "");
		string departmentIds = (model.DepartmentIds != null && model.DepartmentIds.Count > 0 ? string.Join(',', model.DepartmentIds) : "");
		string vehicleIds = (model.VehicleIds != null && model.VehicleIds.Count > 0 ? string.Join(',', model.VehicleIds) : "");
		string? p1 = model.P1;
		string? p2 = model.P2;
		string? p3 = model.P3;
		string? p4 = model.P4;


		DateTime? fromDate = model.FromDate.ToGregorianDateTime();
		DateTime? toDate = model.ToDate.ToGregorianDateTime();

		var parameters = new DynamicParameters();
		parameters.Add("@StartDate", fromDate, DbType.DateTime);
		parameters.Add("@EndDate", toDate, DbType.DateTime);
		parameters.Add("@CompanyId", companyId, DbType.Guid);
		parameters.Add("@GateIds", gateIds, DbType.String);
		parameters.Add("@ShiftIds", shiftIds, DbType.String);
		parameters.Add("@DepartmentIds", departmentIds, DbType.String);
		parameters.Add("@VehicleIds", vehicleIds, DbType.String);
		parameters.Add("@PageIndex", model.PageIndex, DbType.Int32);
		parameters.Add("@PageSize", model.PageSize, DbType.Int32);
		parameters.Add("@FilterAttendanceTime", model.FilterAttendanceTime, DbType.Boolean);
		parameters.Add("@FilterAttendanceOperator", model.FilterAttendanceOperator, DbType.Int32);
		parameters.Add("@FilterAttendanceMinutes", model.FilterAttendanceMinutes, DbType.Int32);
		parameters.Add("@RemoveGap", model.RemoveGap, DbType.Boolean);
		parameters.Add("@P1", p1, DbType.String);
		parameters.Add("@P2", p2, DbType.String);
		parameters.Add("@P3", p3, DbType.String);
		parameters.Add("@P4", p4, DbType.String);
		parameters.Add("@MaximumDifferenceCount", model.MaximumDifferenceCount, DbType.Int32);

		using var multi = await connection.QueryMultipleAsync(
			"[Report].[GetPlaqueMovements]",
			parameters,
			commandType: CommandType.StoredProcedure);

		var totalCount = await multi.ReadSingleAsync<int>();

		var data = (await multi.ReadAsync<PlaqueMovementDto>()).ToList();


		return new Tuple<int, List<PlaqueMovementDto>>(totalCount, data);
	}

	public async ValueTask SendDetectedPlaqueEvents(AlertQueueItem model)
	{
		try
		{
			using var connection = new SqlConnection(_context.Database.GetConnectionString());

			var data = model.Data as PlaqueDetection;

			var procedureParameters = new
			{
				P1 = model.PlaqueItem!.P1,
				P2 = model.PlaqueItem!.P2,
				P3 = model.PlaqueItem!.P3,
				P4 = model.PlaqueItem!.P4,
				CameraId = model.CameraId,
				DetectionDateTime = model.DetectionDate,
				WithoutPlaque = model.PlaqueItem!.WithoutPlaque,
				VehicleCategory = model.PlaqueItem.VehicleCategory
			};

			DynamicParameters parameters = new DynamicParameters();
			parameters.AddDynamicParams(procedureParameters);

			var plaqueEvents = await connection.QueryAsync<DetectedPlaqueEventDto>("[Core].[GetDetectedPlaqueEvents]", param: parameters, commandType: CommandType.StoredProcedure);
			var events = plaqueEvents.ToList();

			foreach (var item in events)
			{
				string plaque = model.PlaqueItem!.WithoutPlaque ? "فاقد پلاک" : $"{model.PlaqueItem!.P1} {model.PlaqueItem!.P2} {model.PlaqueItem!.P3} ایران {model.PlaqueItem!.P4}";
				const string rtl = "\u200F";
				var message =
					$"{rtl}🚨 <b>هشدار {item.AlertTitle}</b>\n\n" +
					$"{rtl}<b>نوع:</b> {item.AlertType.ToDisplayName()}\n" +
					$"{rtl}<b>گیت:</b> {item.GateName}\n" +
					$"{rtl}<b>پلاک:</b> {plaque}\n" +
					$"{rtl}<b>تاریخ و زمان:</b> {model.DetectionDate.ToPersian()}\n\n" +
					$"{rtl}━━━━━━━━━━━━━━━━━━\n" +
					$"{rtl}🤖 <b>سامانه هوشمند دیدیار</b>";

				var plaqueDetectionEvent = new DetectionEvent()
				{
					AlertId = item.AlertId,
					DateTime = model.DetectionDate,
					Contacts = item.Contacts ?? "بدون مخاطب",
					AlertTitle = item.AlertTitle,
					ItemType = DetectionEventItemType.PlaquDetection,
					ItemId = model.PlaqueItem!.PlaqueDetectionId,
					EventText = message,
				};

				await _detectionEventRepository.AddAsync(plaqueDetectionEvent, default);

				string[] phoneNumbers = item.PhoneNumbers?.Split(',').ToArray() ?? new string[]{  };
				string[] baleChatIds = item.BaleChatIds?.Split(',').ToArray() ?? new string[]{  };

				List<AlertNotificationTypes> notificationTypes = item.NotificationTypes
					.Split(',')
					.Select(x => (AlertNotificationTypes)int.Parse(x))
					.ToList();

				if (notificationTypes.Contains(AlertNotificationTypes.Telgram))
				{
					try
					{
						var byteArrayImage = ImageHelper.Base64ToBytes(model.Image);

						await _telegramService.SendEventAsync(
							message,
							byteArrayImage);
					}
					catch { }
				}

				if (notificationTypes.Contains(AlertNotificationTypes.Bale))
				{
					try
					{
						var byteArrayImage = ImageHelper.Base64ToBytes(model.Image);

						await _baleService.SendEventAsync(
							message,
							byteArrayImage,
							baleChatIds);
					}
					catch { }
				}

				if (notificationTypes.Contains(AlertNotificationTypes.SMS))
				{
					foreach (var phoneNumber in phoneNumbers)
					{
						try
						{
							if (item.SmsTemplateId == null)
							{
								await _smsService.SendPlaqueDetectionEvent(phoneNumber, $"هشدار {item.AlertType.ToDisplayName()}", item.GateName, plaque, model.DetectionDate.ToPersian());
							}
							else
							{
								var smsParameters = BuildSmsParameters(item.SmsVariables,model,item);

								await _smsService.VerifySendAsync(phoneNumber, item.SmsTemplateId.Value, smsParameters);
							}
						}
						catch {  }
					}
				}

				await _signalRService.SendEvents(item.PersonsIdsList, plaqueDetectionEvent);
			}
		}
		catch (Exception ex)
		{

		}
	}


	private VerifySendParameter[] BuildSmsParameters(
		string? smsVariables,
		AlertQueueItem model,
		DetectedPlaqueEventDto item)
	{
		string plaque = model.PlaqueItem!.WithoutPlaque
			? "فاقد پلاک"
			: $"{model.PlaqueItem.P1} {model.PlaqueItem.P2} {model.PlaqueItem.P3} ایران {model.PlaqueItem.P4}";

		var availableVariables = new Dictionary<string, string>
		{
			["PLAQUE"] = plaque,

			["DATE"] = model.DetectionDate.ToPersian(),

			["TIME"] = model.DetectionDate.ToString("HH:mm"),

			["GATE"] = item.GateName ?? string.Empty,

			// برای موارد زیر باید اطلاعات مربوطه
			// در DTO یا از طریق Query دریافت شوند.
			// ["CAMERA"] = item.CameraName ?? string.Empty,
			// ["PERSON"] = item.PersonName ?? string.Empty,
			// ["COMPANY"] = item.CompanyName ?? string.Empty,
		};

		if (string.IsNullOrWhiteSpace(smsVariables))
			return Array.Empty<VerifySendParameter>();

		return smsVariables
			.Split(',', StringSplitOptions.RemoveEmptyEntries)
			.Select(x => x.Trim().ToUpperInvariant())
			.Distinct()
			.Where(availableVariables.ContainsKey)
			.Select(variable => new VerifySendParameter(
				variable,
				availableVariables[variable]))
			.ToArray();
	}

}
