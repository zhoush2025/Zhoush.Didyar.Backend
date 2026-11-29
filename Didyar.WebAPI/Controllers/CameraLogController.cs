using Didyar.Application.Repositories.Data;
using Didyar.Application.Utils;
using Didyar.Domain.DTOs.Data.CameraLogs;
using Didyar.Domain.DTOs.Data.FaceRecognitions;
using Didyar.Domain.DTOs.Events.Alerts;
using Didyar.Domain.DTOs.Identity.Persons;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.Entities.Data;
using Didyar.Infrastructure.Implementations.Data;
using Didyar.WebAPI.Hubs;
using Didyar.WebAPI.Utils;
using Microsoft.AspNetCore.Mvc;
using System.Text.RegularExpressions;

namespace Didyar.WebAPI.Controllers;

[Route("[controller]")]
[ApiController]
public class CameraLogController : ControllerBase
{
	private readonly ICameraLogRepository _cameraLogRepository;

	public CameraLogController(ICameraLogRepository cameraLogRepository)
	{
		_cameraLogRepository = cameraLogRepository;
	}

	[HttpPost("[action]")]
	public async ValueTask<PaginationResponseDto<CameraLogListDto>> Get(CameraLogListRequestDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();
		Guid userId = HttpContext.GetUserId();

		var result = await _cameraLogRepository.GetList(model, companyId);

		return result;
	}

	[HttpPost("[action]")]
	public async ValueTask<List<int>> Create(List<InsertCameraLogDto> model)
	{
		List<int> suceessSqliteIds = new List<int>();

		foreach (var item in model)
		{
			try
			{
				var cameraLog = new CameraLog
				{
					CameraId = item.CameraId,
					Text = item.Text,
					DateTime = item.DateTime,
				};

				await _cameraLogRepository.AddAsync(cameraLog, CancellationToken.None);

				suceessSqliteIds.Add(item.SqliteId);
			}
			catch { }
		}

		return suceessSqliteIds;
	}
}
