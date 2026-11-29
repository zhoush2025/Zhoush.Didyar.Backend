using Dapper;
using Didyar.Application.Constants;
using Didyar.Application.ExtensionMethods;
using Didyar.Application.Repositories.Data;
using Didyar.Application.Repositories.Identitty;
using Didyar.Application.Services.Interfaces;
using Didyar.Application.Utils;
using Didyar.Domain.DTOs.Data.FaceRecognitions;
using Didyar.Domain.DTOs.Data.PlaqueDetections;
using Didyar.Domain.DTOs.Events.Alerts;
using Didyar.Domain.DTOs.Reports.FaceRecognition;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.Entities.Data;
using Didyar.Domain.Entities.Module;
using Didyar.Domain.Enums;
using Didyar.Infrastructure.Context;
using Didyar.Infrastructure.Helpers;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Drawing.Printing;
using System.Linq;

namespace Didyar.Infrastructure.Implementations.Data;

public class FaceRecognitionRepository : BaseRepository<FaceRecognition>, IFaceRecognitionRepository
{
	private readonly DatabaseContext _context;
	private readonly IDetectionEventRepository _detectionEventRepository;
	private readonly IPersonRepository _personRepository;
	private readonly ITelegramService _telegramService;
	private readonly IBaleService _baleService;
	private readonly ISmsService _smsService;
	public FaceRecognitionRepository(DatabaseContext context, IDetectionEventRepository detectionEventRepository, IPersonRepository personRepository, ITelegramService telegramService, IBaleService baleService, ISmsService smsService) : base(context)
	{
		_context = context;
		_detectionEventRepository = detectionEventRepository;
		_personRepository = personRepository;
		_telegramService = telegramService;
		_baleService = baleService;
		_smsService = smsService;
	}

	public async ValueTask<bool> CheckDuplicate(Guid cameraId, DateTime dateTime, Guid? personId, float? similarityConfidence)
	{
		var result = await _context.FaceRecognitions
			.AnyAsync(x => x.CameraId == cameraId && x.DateTime == dateTime && x.SimilarityConfidence == similarityConfidence && x.PersonId == personId);

		return result;
	}

	public async ValueTask<FaceRecognitionDashboardDto> GetDashboardData(Guid companyId, DateTime startDate, DateTime endDate)
	{
		string connectionString = _context.Database.GetConnectionString()!;
		using var connection = new SqlConnection(connectionString);

		var parameters = new DynamicParameters();
		parameters.Add("@CompanyId", companyId, DbType.Guid);
		parameters.Add("@StartDate", startDate, DbType.DateTime);
		parameters.Add("@EndDate", endDate, DbType.DateTime);

		var result = await connection.QuerySingleOrDefaultAsync<FaceRecognitionDashboardDto>(
			"[Data].[GetFaceRecognitionDashboardData]",
			parameters,
			commandType: CommandType.StoredProcedure
		);

		return result;
	}

	public async ValueTask<PaginationResponseDto<FaceRecognitionListDto>> GetList(FaceRecognitionListRequestDto model, Guid companyId)
	{
		string connectionString = _context.Database.GetConnectionString()!;
		using var connection = new SqlConnection(connectionString);

		DateTime? fromDate = model.FromDate.ToGregorianDateTime();
		DateTime? toDate = model.ToDate.ToGregorianDateTime();

		if (model.FaceRecognitionConfidence == null)
		{
			var setting = await _context.Settings
				.FirstOrDefaultAsync(x => x.Key == SettingKeys.FaceRecognitionConfidence);

			model.FaceRecognitionConfidence = setting?.Value != null
				? Convert.ToInt32(setting.Value)
				: 35;
		}

		var parameters = new DynamicParameters();

		parameters.Add("@CompanyId", companyId, DbType.Guid);
		parameters.Add("@FromDate", fromDate, DbType.DateTime);
		parameters.Add("@ToDate", toDate, DbType.DateTime);

		parameters.Add("@CameraIds",
			model.CameraIds.Any() ? string.Join(",", model.CameraIds) : null,
			DbType.String);

		parameters.Add("@GateIds",
			model.GateIds.Any() ? string.Join(",", model.GateIds) : null,
			DbType.String);

		parameters.Add("@PersonIds",
			model.PersonIds.Any() ? string.Join(",", model.PersonIds) : null,
			DbType.String);

		parameters.Add("@ShiftIds",
			model.ShiftIds.Any() ? string.Join(",", model.ShiftIds) : null,
			DbType.String);

		parameters.Add("@DepartmentIds",
			model.DepartmentIds.Any() ? string.Join(",", model.DepartmentIds) : null,
			DbType.String);

		parameters.Add("@ShowOnlyUnknowns", model.ShowOnlyUnknowns, DbType.Boolean);
		parameters.Add("@FaceRecognitionConfidence", model.FaceRecognitionConfidence, DbType.Int32);
		parameters.Add("@PageIndex", model.PageIndex, DbType.Int32);
		parameters.Add("@PageSize", model.PageSize, DbType.Int32);
		parameters.Add("@ShowDeleted", model.ShowDeleted, DbType.Boolean);

		var result = (await connection.QueryAsync<FaceRecognitionListDto>(
			"[Data].[GetFaceRecognitionList]",
			parameters,
			commandType: CommandType.StoredProcedure)).ToList();

		return new PaginationResponseDto<FaceRecognitionListDto>
		{
			Data = result,
			TotalCount = result.FirstOrDefault()?.TotalCount ?? 0,
		};
	}

	public async ValueTask<List<FaceRecognitionListDto>> GetPersonActivity(PersonActivityRequestDto model)
	{
		DateTime? fromDate = model.FromDate.ToGregorianDateTime();
		DateTime? toDate = model.ToDate.ToGregorianDateTime();

		if (model.FaceRecognitionConfidence == null)
		{
			var faceRecognitionConfidenceSetting = await _context.Settings.FirstOrDefaultAsync(x => x.Key == SettingKeys.FaceRecognitionConfidence);

			model.FaceRecognitionConfidence = faceRecognitionConfidenceSetting?.Value != null ?
				Convert.ToInt32(faceRecognitionConfidenceSetting.Value) : 35;
		}

		var query = _context.FaceRecognitions
						.Include(x => x.Camera)
						.Where(x => x.PersonId == model.PersonId &&
									x.SimilarityConfidence >= model.FaceRecognitionConfidence &&
									(fromDate == null || x.DateTime >= fromDate) &&
									(toDate == null || x.DateTime <= toDate)
						)
						.OrderByDescending(x => x.DateTime)
						.Select(x => new FaceRecognitionListDto()
						{
							FaceRecognitionId = x.FaceRecognitionId,
							PersonId = x.SimilarityConfidence >= model.FaceRecognitionConfidence ? x.PersonId : null,
							CameraName = x.Camera.Name,
							GateName = x.Camera.InputGates
										.OrderBy(g => g.GateId)
										.Select(g => g.Name)
										.FirstOrDefault()
										??
										x.Camera.OutputGates
											.OrderBy(g => g.GateId)
											.Select(g => g.Name)
											.FirstOrDefault()
										??
										"---",
							DateTime = x.DateTime.ToPersian(),
							ImageAddress = x.ImageAddress,
							Thumbnail = x.Thumbnail,
							SimilarityConfidence = x.SimilarityConfidence,
							PersonFullName = x.SimilarityConfidence >= model.FaceRecognitionConfidence && x.Person != null ? $"{x.Person!.FirstName} {x.Person.LastName}" : "ناشناس"
						})
						.AsQueryable();

		var res = await query.ToListAsync();

		return res;
	}

	public async ValueTask<Tuple<int, List<PersonnelMovementDto>>> GetPersonnelMovements(GetPersonnelMovementRequestDto model, Guid companyId)
	{
		string connectionString = _context.Database.GetConnectionString()!;
		using var connection = new SqlConnection(connectionString);

		string personIds = (model.PersonIds != null && model.PersonIds.Count > 0 ? string.Join(',', model.PersonIds) : "");
		string gateIds = (model.GateIds != null && model.GateIds.Count > 0 ? string.Join(',', model.GateIds) : "");
		string shiftIds = (model.ShiftIds != null && model.ShiftIds.Count > 0 ? string.Join(',', model.ShiftIds) : "");
		string departmentIds = (model.DepartmentIds != null && model.DepartmentIds.Count > 0 ? string.Join(',', model.DepartmentIds) : "");

		DateTime? fromDate = model.FromDate.ToGregorianDateTime();
		DateTime? toDate = model.ToDate.ToGregorianDateTime();

		var parameters = new DynamicParameters();
		parameters.Add("@StartDate", fromDate, DbType.DateTime);
		parameters.Add("@EndDate", toDate, DbType.DateTime);
		parameters.Add("@CompanyId", companyId, DbType.Guid);
		parameters.Add("@GateIds", gateIds, DbType.String);
		parameters.Add("@PersonIds", personIds, DbType.String);
		parameters.Add("@ShiftIds", shiftIds, DbType.String);
		parameters.Add("@DepartmentIds", departmentIds, DbType.String);
		parameters.Add("@PageIndex", model.PageIndex, DbType.Int32);
		parameters.Add("@PageSize", model.PageSize, DbType.Int32);
		parameters.Add("@FilterAttendanceTime", model.FilterAttendanceTime, DbType.Boolean);
		parameters.Add("@FilterAttendanceOperator", model.FilterAttendanceOperator, DbType.Int32);
		parameters.Add("@FilterAttendanceMinutes", model.FilterAttendanceMinutes, DbType.Int32);
		parameters.Add("@RemoveGap", model.RemoveGap, DbType.Boolean);
		parameters.Add("@GapMinutes", model.GapMinutes, DbType.Int32);
		parameters.Add("@FaceRecognitionConfidence", model.FaceRecognitionConfidence, DbType.Int32);

		using var multi = await connection.QueryMultipleAsync(
			"[Data].[GetPersonnelMovements]",
			parameters,
			commandType: CommandType.StoredProcedure);

		var totalCount = await multi.ReadSingleAsync<int>();

		var data = (await multi.ReadAsync<PersonnelMovementDto>()).ToList();


		return new Tuple<int, List<PersonnelMovementDto>>(totalCount, data);
	}

	public async ValueTask SendDetectedFaceEvents(AlertQueueItem model)
	{
		try
		{
			using var connection = new SqlConnection(_context.Database.GetConnectionString());

			var faceRecognitionConfidenceSetting = await _context.Settings.FirstOrDefaultAsync(x => x.Key == SettingKeys.FaceRecognitionConfidence);
			var faceRecognitionConfidence = faceRecognitionConfidenceSetting?.Value != null ?
				Convert.ToInt32(faceRecognitionConfidenceSetting.Value) : 35;

			var data = model.Data as FaceRecognition;

			var person = await _personRepository.GetByIdAsync(default, data!.PersonId ?? Guid.Empty);

			var procedureParameters = new
			{
				PersonId = data.PersonId,
				CameraId = model.CameraId,
				DetectionDateTime = model.DetectionDate,
				SimilarityConfidence = model.FaceItem!.SimilarityConfidence
			};

			DynamicParameters parameters = new DynamicParameters();
			parameters.AddDynamicParams(procedureParameters);

			var plaqueEvents = await connection.QueryAsync<DetectedPlaqueEventDto>("[Core].[GetDetectedFaceEvents]", param: parameters, commandType: CommandType.StoredProcedure);
			var events = plaqueEvents.ToList();

			string personName = model.FaceItem!.SimilarityConfidence < faceRecognitionConfidence ? "تردد ناشناس" : $"{person!.FirstName} {person!.LastName}";

			const string rtl = "\u200F";

			foreach (var item in events)
			{
				var message =
					$"{rtl}🚨 <b>هشدار {item.AlertTitle}</b>\n\n" +
					$"{rtl}<b>نوع:</b> {item.AlertType.ToDisplayName()}\n" +
					$"{rtl}<b>گیت:</b> {item.GateName}\n" +
					$"{rtl}<b>پرسنل:</b> {personName}\n" +
					$"{rtl}<b>تاریخ و زمان:</b> {model.DetectionDate.ToPersian()}\n\n" +
					$"{rtl}━━━━━━━━━━━━━━━━━━\n" +
					$"{rtl}🤖 <b>سامانه هوشمند دیدیار</b>";

				var plaqueDetectionEvent = new DetectionEvent()
				{
					AlertId = item.AlertId,
					DateTime = model.DetectionDate,
					Contacts = item.Contacts ?? "بدون مخاطب",
					AlertTitle = item.AlertTitle,
					ItemType = DetectionEventItemType.FaceDetection,
					ItemId = model.FaceItem!.FaceRecognitionId,
					EventText = message,
				};

				await _detectionEventRepository.AddAsync(plaqueDetectionEvent, default);

				string[] phoneNumbers = item.PhoneNumbers?.Split(',').ToArray() ?? new string[] { };
				string[] baleChatIds = item.BaleChatIds?.Split(',').ToArray() ?? new string[] { };

				List<AlertNotificationTypes> notificationTypes = item.NotificationTypes?
					.Split(',')
					.Select(x => (AlertNotificationTypes)int.Parse(x))
					.ToList() ?? new List<AlertNotificationTypes>();

				if (item.AlertType == AlertType.TrafficCount) 
				{
					message += $"{rtl}<b>تعداد تردد:</b> {item.TrafficCount}\n";
				}

				if (item.AlertType == AlertType.StayMinute)
				{
					message += $"{rtl}<b>مدت زمان حضور:</b> {DateTimeHelper.FormatDuration(item.StayMinutes)}\n";
				}

				message += $"{rtl}━━━━━━━━━━━━━━━━━━\n" +
					$"{rtl}🤖 <b>سامانه هوشمند دیدیار</b>";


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
					catch { };
				}

				if (notificationTypes.Contains(AlertNotificationTypes.SMS))
				{
					try
					{
						await _smsService.BulkSendAsync(message, phoneNumbers);
					}
					catch { };	
				}

				//if (phoneNumbers.Length > 0)
				//{
				//	var res = await _smsService.BulkSendAsync(message, phoneNumbers);
				//}
			}
		}
		catch (Exception ex)
		{

		}
	}
}
