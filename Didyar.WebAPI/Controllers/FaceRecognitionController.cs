using Azure.Core;
using Didyar.Application.Constants;
using Didyar.Application.ExtensionMethods;
using Didyar.Application.Repositories.Data;
using Didyar.Application.Services.Implementations;
using Didyar.Application.Services.Interfaces;
using Didyar.Application.Utils;
using Didyar.Domain.DTOs.Data.FaceRecognitions;
using Didyar.Domain.DTOs.Data.PlaqueDetections;
using Didyar.Domain.DTOs.Events.Alerts;
using Didyar.Domain.DTOs.Reports.Attendances;
using Didyar.Domain.DTOs.Reports.FaceRecognition;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.Entities.Data;
using Didyar.Domain.Enums;
using Didyar.WebAPI.Attributes;
using Didyar.WebAPI.Hubs;
using Didyar.WebAPI.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace Didyar.WebAPI.Controllers;

[Route("[controller]")]
[ApiController]
public class FaceRecognitionController : ControllerBase
{
	private readonly IFaceRecognitionRepository _faceRecognitionRepository;
	private readonly IAlertQueue _alertQueue;
	private readonly IWebHostEnvironment _env;
	private readonly DidyarHub _didyarHub;
	private readonly IReportService _reportService;

	public FaceRecognitionController(IFaceRecognitionRepository faceRecognitionRepository, IWebHostEnvironment env, IAlertQueue alertQueue, DidyarHub didyarHub, IReportService reportService)
	{
		_faceRecognitionRepository = faceRecognitionRepository;
		_env = env;
		_alertQueue = alertQueue;
		_didyarHub = didyarHub;
		_reportService = reportService;
	}

	[HttpPost("[action]")]
	[JwtAuthorize]
	public async ValueTask<PaginationResponseDto<FaceRecognitionListDto>> Get(FaceRecognitionListRequestDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();
		var result = await _faceRecognitionRepository.GetList(model, companyId);

		return result;
	}

	[HttpPost("[action]")]
	[JwtAuthorize]
	public async ValueTask<List<FaceRecognitionListDto>> GetPersonActivity(PersonActivityRequestDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();
		var result = await _faceRecognitionRepository.GetPersonActivity(model);

		return result;
	}

	[HttpGet("[action]")]
	[JwtAuthorize]
	public async ValueTask<FaceRecognitionDashboardDto> GetDashboardData()
	{
		Guid companyId = HttpContext.GetCompanyId();

		var today = DateTime.Today;
		var startDate = today;
		var endDate = today.AddDays(1);

		var result = await _faceRecognitionRepository.GetDashboardData(companyId, startDate, endDate);

		return result;
	}

	[HttpPost("[action]")]
	[JwtAuthorize]
	public async ValueTask<PaginationResponseDto<GetPersonnelMovementResponseDto>> GetPersonnelMovements(GetPersonnelMovementRequestDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		var data = await _faceRecognitionRepository.GetPersonnelMovements(model, companyId);

		var result = new PaginationResponseDto<GetPersonnelMovementResponseDto>();
		result.TotalPageCount = (int)Math.Ceiling(data.Item1 / (double)model.PageSize);

		var mappedData = TransformToResponseDto(data.Item2);

		result.Data = mappedData;

		return result;
	}

	[HttpPost("[action]")]
	[JwtAuthorize]
	public async ValueTask<FileContentResult> GetPersonnelMovementsExcel(GetPersonnelMovementRequestDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		model.PageSize = int.MaxValue;

		var data = await _faceRecognitionRepository.GetPersonnelMovements(model, companyId);

		var result = new PaginationResponseDto<GetPersonnelMovementResponseDto>();
		result.TotalPageCount = (int)Math.Ceiling(data.Item1 / (double)model.PageSize);

		var mappedData = TransformToResponseDto(data.Item2);

		result.Data = mappedData;



		var fileBytes = await new ExcelGenerator().ExportPersonnelMovementsToExcelAsync(model, result);
		var fileName = $"PersonnelMovements_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";


		return File(fileBytes,
			"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
			fileName);
	}

	[HttpPost("[action]")]
	public async ValueTask<List<int>> Create(List<InsertFaceRecognitionDto> model)
	{
		List<int> suceessSqliteIds = new List<int>();

		foreach (var item in model)
		{
			if (item.PersonId != null && item.SimilarityConfidence > 30)
			{
				var isDuplicate = await _faceRecognitionRepository.CheckDuplicate(item.CameraId, item.DateTime, item.PersonId, item.SimilarityConfidence);

				if (isDuplicate)
				{
					suceessSqliteIds.Add(item.SqliteId);
					continue;
				}
			}

			try
			{
				var fileName = $"{Guid.NewGuid()}.jpg";
				var today = item.DateTime.ToString("yyyy-MM-dd").ToPersianDate().Replace("/", "-");
				var folderPath = Path.Combine(_env.WebRootPath, "face-recognition-images", item.CameraId.ToString(), today);

				if (!Directory.Exists(folderPath))
				{
					Directory.CreateDirectory(folderPath);
				}

				var imagePath = Path.Combine("face-recognition-images", item.CameraId.ToString(), today, fileName);

				var fullPath = Path.Combine(folderPath, fileName);

				var base64Data = Regex.Replace(item.Image, @"^data:image\/[a-zA-Z]+;base64,", string.Empty);

				byte[] imageBytes = Convert.FromBase64String(base64Data);
				await System.IO.File.WriteAllBytesAsync(fullPath, imageBytes);

				string thumbnail = ImageHelper.GenerateThumbnailBase64(base64Data);

				var faceRecognition = new FaceRecognition
				{
					CameraId = item.CameraId,
					DateTime = item.DateTime,
					DirectionType = item.DirectionType,
					ImageAddress = imagePath.Replace("\\", "/"),
					PersonId = item.PersonId,
					RegisterDateTime = DateTime.Now,
					Thumbnail = thumbnail,
					SimilarityConfidence = item.SimilarityConfidence,
				};

				await _faceRecognitionRepository.AddAsync(faceRecognition, CancellationToken.None);

				await _alertQueue.QueueAsync(new AlertQueueItem()
				{
					CameraId = item.CameraId,
					Data = faceRecognition,
					DetectionDate = item.DateTime,
					FaceItem = new FaceRecognitionAlertQueueItem()
					{
						FaceRecognitionId = faceRecognition.FaceRecognitionId,
						PersonId = item.PersonId,
						SimilarityConfidence = item.SimilarityConfidence
					},
					Image = item.Image
				});

				var signalrData = new FaceRecognitionSignalrDto()
				{
					CameraId = item.CameraId,
					DateTime = item.DateTime.ToPersian(),
					PersonId = item.PersonId,
					ImageAddress = faceRecognition.ImageAddress,
					SimilarityConfidence = item.SimilarityConfidence,
				};

				await _didyarHub.OnNewPersonMovementReceived(signalrData);

				suceessSqliteIds.Add(item.SqliteId);
			}
			catch { }
		}

		return suceessSqliteIds;
	}

	[HttpDelete("[action]/{id}")]
	public async ValueTask<bool> Delete(Guid id)
	{
		var faceRecognition = await _faceRecognitionRepository.GetByIdAsync(CancellationToken.None, id);
		if (faceRecognition == null)
			throw new AppException(ResponseStatusCode.NotFound.ToDisplayName(), ResponseStatusCode.NotFound.ToValue());

		await _faceRecognitionRepository.DeleteAsync(faceRecognition, CancellationToken.None);

		return true;
	}

	[HttpPost("[action]/{id}")]
	public async ValueTask<bool> Restore(Guid id)
	{
		var faceRecognition = await _faceRecognitionRepository.Entities.IgnoreQueryFilters().FirstOrDefaultAsync(x => x.FaceRecognitionId == id);
		if (faceRecognition == null)
			throw new AppException(ResponseStatusCode.NotFound.ToDisplayName(), ResponseStatusCode.NotFound.ToValue());

		faceRecognition.IsDeleted = false;
		await _faceRecognitionRepository.UpdateAsync(faceRecognition, default);

		return true;
	}

	[HttpPost("[action]")]
	public async ValueTask<bool> SetUnknownPerson(SetUnknownPersonDto model)
	{
		FaceRecognition? faceRecognition = await _faceRecognitionRepository.GetByIdAsync(CancellationToken.None, model.FaceRecognitionId);
		if (faceRecognition == null)
			throw new AppException("خطا در پردازش اطلاعات", ResponseStatusCode.NotFound.ToValue());

		Guid? personId = model.PersonId == Guid.Empty ? null : model.PersonId;

		faceRecognition.PersonId = personId;
		faceRecognition.SimilarityConfidence = 100;

		await _faceRecognitionRepository.UpdateAsync(faceRecognition, CancellationToken.None);

		return true;
	}

	#region Private Methods
	private List<GetPersonnelMovementResponseDto> TransformToResponseDto(List<PersonnelMovementDto> dbResults)
	{
		var result = dbResults
			.GroupBy(x => new { x.PersonId, x.PersonName })
			.Select(personGroup => new GetPersonnelMovementResponseDto
			{
				PersonId = personGroup.Key.PersonId,
				PersonName = personGroup.Key.PersonName,

				Gates = personGroup
					.GroupBy(x => new { x.GateId, x.GateName })
					.Select(gateGroup => new GateMovementDto
					{
						GateId = gateGroup.Key.GateId,
						GateName = gateGroup.Key.GateName,

						Days = gateGroup
							.GroupBy(x => x.EventDate)
							.Select(dayGroup =>
							{
								var totalMinutes = dayGroup
									.Select(x => x.TotalAttendanceMinutes)
									.FirstOrDefault();

								return new DayMovementDto
								{
									Day = dayGroup.Key,

									Movements = dayGroup
										.Where(x => !string.IsNullOrEmpty(x.PersianEnterTime))
										.Select(movement => new MovementDto
										{
											EnterTime = movement.PersianEnterTime,
											ExitTime = movement.PersianExitTime
										})
										.ToList(),

									TotalPresence = totalMinutes.ToPersianDuration(),

									TotalPresenceInMinutes = totalMinutes
								};
							})
							.ToList()
					})
					.ToList()
			})
			.ToList();

		return result;
	}
	#endregion
}
