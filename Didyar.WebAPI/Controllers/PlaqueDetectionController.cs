using Didyar.Application.ExtensionMethods;
using Didyar.Application.Repositories.Data;
using Didyar.Application.Services.Interfaces;
using Didyar.Application.Utils;
using Didyar.Domain.DTOs.Data.FaceRecognitions;
using Didyar.Domain.DTOs.Data.PlaqueDetections;
using Didyar.Domain.DTOs.Events.Alerts;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.Entities.Data;
using Didyar.Domain.Enums;
using Didyar.WebAPI.Attributes;
using Didyar.WebAPI.Hubs;
using Didyar.WebAPI.Utils;
using Microsoft.AspNetCore.Mvc;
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
	public async ValueTask<List<int>> Create(List<InsertPlaqueDetectionDto> model)
	{
		List<int> suceessSqliteIds = new List<int>();

		foreach (var item in model)
		{
			var isDuplicate = await _plaqueDetectionRepository.CheckDuplicate(item.CameraId, item.DetectionDate);

			if (!isDuplicate)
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
						},
						CameraId = item.CameraId,
						DetectionDate = item.DetectionDate,
						Image = item.Image,
						Data = detection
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
}
