using Didyar.Application.Constants;
using Didyar.Application.ExtensionMethods;
using Didyar.Application.Repositories.Data;
using Didyar.Application.Services.Interfaces;
using Didyar.Application.Utils;
using Didyar.Domain.DTOs.Data.FaceRecognitions;
using Didyar.Domain.DTOs.Data.PlaqueDetections;
using Didyar.Domain.DTOs.Events.Alerts;
using Didyar.Domain.DTOs.Reports.FaceRecognition;
using Didyar.Domain.DTOs.Reports.PlaqueDetection;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.Entities.Data;
using Didyar.Domain.Enums;
using Didyar.Infrastructure.Implementations.Data;
using Didyar.WebAPI.Attributes;
using Didyar.WebAPI.Hubs;
using Didyar.WebAPI.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace Didyar.WebAPI.Controllers;

[Route("[controller]")]
[ApiController]
public class PlaqueDetectionController : ControllerBase
{
	private readonly IPlaqueDetectionRepository _plaqueDetectionRepository;
	private readonly IAlertQueue _alertQueue;
	private readonly DidyarHub _didyarHub;
	private readonly IWebHostEnvironment _env;

	public PlaqueDetectionController(IPlaqueDetectionRepository plaqueDetectionRepository, IWebHostEnvironment env, IAlertQueue alertQueue, DidyarHub didyarHub)
	{
		_plaqueDetectionRepository = plaqueDetectionRepository;
		_env = env;
		_alertQueue = alertQueue;
		_didyarHub = didyarHub;
	}

	[HttpPost("[action]")]
	[JwtAuthorize]
	public async ValueTask<PaginationResponseDto<PlaqueDetectionListDto>> Get(PlaqueDetectionListRequestDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		var result = await _plaqueDetectionRepository.GetList(model, companyId);

		return result;
	}

	[HttpPost("[action]")]
	[JwtAuthorize]
	public async ValueTask<PlaqueDetectionDashboardDto> GetDashbaordData(PlaqueDetectionDashboardRequestDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		var result = await _plaqueDetectionRepository.GetPlaqueDetectionDashboard(model, companyId);

		return result;
	}

	[HttpPost("[action]")]
	[JwtAuthorize]
	public async ValueTask<PaginationResponseDto<GetPlaqueMovementResponseDto>> GetPlaqueMovements(GetPlaqueMovementRequestDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		var data = await _plaqueDetectionRepository.GetPlaqueMovements(model, companyId);

		var result = new PaginationResponseDto<GetPlaqueMovementResponseDto>();
		result.TotalPageCount = (int)Math.Ceiling(data.Item1 / (double)model.PageSize);

		var mappedData = TransformToResponseDto(data.Item2);

		result.Data = mappedData;

		return result;
	}

	[HttpPost("[action]")]
	[JwtAuthorize]
	public async ValueTask<FileContentResult> GetPlaqueMovementsExcel(GetPlaqueMovementRequestDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		model.PageSize = int.MaxValue;

		var data = await _plaqueDetectionRepository.GetPlaqueMovements(model, companyId);

		var result = new PaginationResponseDto<GetPlaqueMovementResponseDto>();
		result.TotalPageCount = (int)Math.Ceiling(data.Item1 / (double)model.PageSize);

		var mappedData = TransformToResponseDto(data.Item2);

		result.Data = mappedData;

		var fileBytes = await new ExcelGenerator()
			.ExportPlaqueMovementsToExcelAsync(model, result);

		var fileName = $"PlaqueMovements_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

		return File(
			fileBytes,
			"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
			fileName
		);
	}

	[HttpPost("[action]")]
	public async ValueTask<List<int>> Create(List<InsertPlaqueDetectionDto> model)
	{
		List<int> suceessSqliteIds = new List<int>();

		foreach (var item in model)
		{
			//var isDuplicate = await _plaqueDetectionRepository.CheckDuplicate(item.CameraId, item.DetectionDate);

			//if (!isDuplicate)
			if (true)
			{
				try
				{
					var fileName = $"{Guid.NewGuid()}.jpg";
					var today = item.DetectionDate.ToString("yyyy-MM-dd").ToPersianDate().Replace("/", "-");
					var folderPath = Path.Combine(_env.WebRootPath, "plaque-detection-images", item.CameraId.ToString(), today);

					if (!Directory.Exists(folderPath))
					{
						Directory.CreateDirectory(folderPath);
					}

					var imagePath = Path.Combine("plaque-detection-images", item.CameraId.ToString(), today, fileName);

					var fullPath = Path.Combine(folderPath, fileName);

					var base64Data = Regex.Replace(item.Image, @"^data:image\/[a-zA-Z]+;base64,", string.Empty);

					byte[] imageBytes = Convert.FromBase64String(base64Data);
					await System.IO.File.WriteAllBytesAsync(fullPath, imageBytes);

					var (p1, p2, p3, p4) = PlaqueHelper.Parse(item.PlaqueString);

					string thumbnail = ImageHelper.GenerateThumbnailBase64(base64Data);

					var detection = new PlaqueDetection
					{
						CameraId = item.CameraId,
						DirectionType = DirectionType.MovingDownward,
						DateTime = item.DetectionDate,
						P1 = p1,
						P2 = p2,
						P3 = p3,
						P4 = p4,
						PlaqueText = item.PlaqueString,
						ImageAddress = imagePath.Replace("\\", "/"),
						Thumbnail = thumbnail,
						RegisterDateTime = DateTime.Now,
						VehicleConfidence = null,
						VehicleType = item.VehicleTypeEnum,
						PlaqueImage = item.PlaqueImage ?? string.Empty,
					};

					await _plaqueDetectionRepository.AddAsync(detection, CancellationToken.None);

					await _alertQueue.QueueAsync(new AlertQueueItem
					{
						PlaqueItem = new PlaqueDetectionAlertQueueItem()
						{
							PlaqueDetectionId = detection.PlaqueDetectionId,
							P1 = p1,
							P2 = p2,
							P3 = p3,
							P4 = p4,
							WithoutPlaque = item.PlaqueImage == null && item.VehicleTypeEnum != null && item.VehicleTypeEnum != VehicleType.Motorcycle,
							VehicleCategory = item.VehicleTypeEnum.HasValue ? (int)item.VehicleTypeEnum.Value : null
						},
						CameraId = item.CameraId,
						DetectionDate = item.DetectionDate,
						Image = item.Image,
						Data = detection,
					});

					var signalrData = new PlaqueDetectionSignalrDto()
					{
						CameraId = item.CameraId,
						DateTime = item.DetectionDate.ToPersian(),
						ImageAddress = detection.ImageAddress,
						P1 = detection.P1,
						P2 = detection.P2,
						P3 = detection.P3,
						P4 = detection.P4,
						VehicleType = item.VehicleTypeEnum?.ToDisplayName() ?? "---"
					};

					await _didyarHub.OnNewVehicleMovementReceived(signalrData);

					suceessSqliteIds.Add(item.SqliteId);
				}
				catch { }
			}
			else
			{
				suceessSqliteIds.Add(item.SqliteId);
			}
		}

		return suceessSqliteIds;
	}

	[HttpDelete("[action]/{id}")]
	public async ValueTask<bool> Delete(Guid id)
	{
		var plaqueDetection = await _plaqueDetectionRepository.GetByIdAsync(CancellationToken.None, id);
		if (plaqueDetection == null)
			throw new AppException(ResponseStatusCode.NotFound.ToDisplayName(), ResponseStatusCode.NotFound.ToValue());

		await _plaqueDetectionRepository.DeleteAsync(plaqueDetection, CancellationToken.None);

		return true;
	}

	[HttpPost("[action]/{id}")]
	public async ValueTask<bool> Restore(Guid id)
	{
		var plaqueDetection = await _plaqueDetectionRepository.Entities.IgnoreQueryFilters().FirstOrDefaultAsync(x => x.PlaqueDetectionId == id);
		if (plaqueDetection == null)
			throw new AppException(ResponseStatusCode.NotFound.ToDisplayName(), ResponseStatusCode.NotFound.ToValue());

		plaqueDetection.IsDeleted = false;
		await _plaqueDetectionRepository.UpdateAsync(plaqueDetection, default);

		return true;
	}

	[HttpPost("[action]")]
	[JwtAuthorize]
	public async ValueTask<List<PlaqueItemListDto>> GetItemList(PlaqueItemListRequestDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		var res = await _plaqueDetectionRepository.GetItemList(model, companyId);

		return res;
	}

	[HttpPost("[action]")]
	[JwtAuthorize]
	public async ValueTask<List<PlaqueHistoryListDto>> GetPlaqueHistory(PlaqueHistoryListRequestDto model)
	{
		var res = await _plaqueDetectionRepository.GetPlaqueHistory(model);

		return res;
	}


	#region Private Methods
	private List<GetPlaqueMovementResponseDto> TransformToResponseDto(List<PlaqueMovementDto> dbResults)
	{
		var result = dbResults
			.GroupBy(x => new { x.PlaqueText, x.P1, x.P2, x.P3, x.P4, x.PersonName })
			.Select(plaqueGroup => new GetPlaqueMovementResponseDto
			{
				PlaqueText = plaqueGroup.Key.PlaqueText,
				P1 = plaqueGroup.Key.P1,
				P2 = plaqueGroup.Key.P2,
				P3 = plaqueGroup.Key.P3,
				P4 = plaqueGroup.Key.P4,
				PersonName = plaqueGroup.Key.PersonName,
				Gates = plaqueGroup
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
