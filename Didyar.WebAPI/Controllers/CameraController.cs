using Didyar.Application.Constants;
using Didyar.Application.ExtensionMethods;
using Didyar.Application.Repositories.Core;
using Didyar.Domain.DTOs.Core.Cameras;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.Entities.Core;
using Didyar.Domain.Enums;
using Didyar.WebAPI.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Didyar.WebAPI.Controllers;

[Route("[controller]")]
[ApiController]
//[JwtAuthorize]
public class CameraController : ControllerBase
{
	private readonly ICameraRepository _cameraRepository;
	private readonly ICameraRegionRepository _cameraRegionRepository;

	public CameraController(ICameraRepository cameraRepository, ICameraRegionRepository cameraRegionRepository)
	{
		_cameraRepository = cameraRepository;
		_cameraRegionRepository = cameraRegionRepository;
	}

	[HttpPost("[action]")]
	public async ValueTask<PaginationResponseDto<CameraListDto>> Get(CameraListRequestDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		var result = await _cameraRepository.GetList(model, companyId);

		return result;
	}

	[HttpPost("[action]/{cameraId}")]
	public async ValueTask<CameraDto> Get(Guid cameraId)
	{
		var result = await _cameraRepository.GetById(cameraId);

		return result;
	}

	[HttpGet("[action]")]
	public async Task<List<CameraListDto>> GetCameras()
	{
		Guid companyId = HttpContext.GetCompanyId();

		var res = await _cameraRepository.GetCameras(companyId);

		return res;
	}

	[HttpPost("[action]")]
	public async Task<List<CameraItemListDto>> GetItemList()
	{
		Guid companyId = HttpContext.GetCompanyId();

		var res = await _cameraRepository.GetItemList(companyId);

		return res;
	}

	[HttpPost("[action]")]
	public async ValueTask<Guid> Create([FromBody] InsertCameraDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		var camera = new Camera
		{
			Name = model.Name,
			CompanyId = companyId,
			RTSP = model.RTSP,
			HTTP = model.HTTP,
			Width = model.Width,
			Height = model.Height,
			IP = model.IP,
			FPS = model.FPS,
			IsActive = model.IsActive,
			Regions = model.Regions.Select(regionDto => new CameraRegion
			{
				CameraRegionId = Guid.NewGuid(),
				Name = regionDto.Name,
				Coordinates = regionDto.Coordinates,
				PictureSize = regionDto.PictureSize
			}).ToList()
		};

		await _cameraRepository.AddAsync(camera, CancellationToken.None);

		return camera.CameraId;
	}

	[HttpPost("[action]")]
	public async ValueTask<Guid> Update([FromBody] UpdateCameraDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		Camera? camera = await _cameraRepository.Entities.Include(x => x.Regions).FirstOrDefaultAsync(x => x.CameraId == model.CameraId);

		if (camera == null)
		{
			throw new AppException("دوربین با این مشخصات یافت نشد", ResponseStatusCode.NotFound.ToValue());
		}

		camera.Name = model.Name;
		camera.RTSP = model.RTSP;
		camera.HTTP = model.HTTP;
		camera.Width = model.Width;
		camera.Height = model.Height;
		camera.IP = model.IP;
		camera.FPS = model.FPS;
		camera.IsActive = model.IsActive;


		var dtoRegionIds = model.Regions?.Where(r => r.CameraRegionId != Guid.Empty)
									 .Select(r => r.CameraRegionId)
									 .ToList() ?? new List<Guid>();

		// حذف ریجن هایی که در مدل نیستند 
		var regionsToRemove = camera.Regions?
			.Where(r => !dtoRegionIds.Contains(r.CameraRegionId))
			.ToList() ?? new List<CameraRegion>();

		await _cameraRegionRepository.DeleteRangeAsync(regionsToRemove, CancellationToken.None);

		// بروزرسانی و اضافه کردن Regionها
		foreach (var regionDto in model.Regions)
		{
			if (regionDto.CameraRegionId != Guid.Empty)
			{
				// بروزرسانی
				var existingRegion = camera.Regions
					.FirstOrDefault(r => r.CameraRegionId == regionDto.CameraRegionId);

				if (existingRegion != null)
				{
					existingRegion.Name = regionDto.Name;
					existingRegion.Coordinates = regionDto.Coordinates;
				}
			}
			else
			{
				// افزودن جدید
				var newRegion = new CameraRegion
				{
					CameraRegionId = Guid.NewGuid(),
					Name = regionDto.Name,
					Coordinates = regionDto.Coordinates,
					CameraId = camera.CameraId,
					PictureSize = regionDto.PictureSize,
				};

				await _cameraRegionRepository.AddAsync(newRegion, CancellationToken.None);
			}
		}

		await _cameraRepository.UpdateAsync(camera, CancellationToken.None);

		return camera.CameraId;
	}

	[HttpDelete("[action]/{id}")]
	public async ValueTask<bool> Delete(Guid id)
	{
		var camera = await _cameraRepository.GetByIdAsync(CancellationToken.None, id);
		if (camera == null)
			throw new AppException(ResponseStatusCode.NotFound.ToDisplayName(), ResponseStatusCode.NotFound.ToValue());

		await _cameraRepository.DeleteAsync(camera, CancellationToken.None);

		return true;
	}
}
