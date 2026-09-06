using Didyar.Application.Constants;
using Didyar.Application.ExtensionMethods;
using Didyar.Application.Repositories.Core;
using Didyar.Domain.DTOs.Core.Gates;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.Entities.Core;
using Didyar.Domain.Enums;
using Didyar.Infrastructure.Implementations.Core;
using Didyar.WebAPI.Attributes;
using Didyar.WebAPI.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Didyar.WebAPI.Controllers;

[Route("[controller]")]
[ApiController]
[JwtAuthorize]
public class GateController : ControllerBase
{
	private readonly IGateRepository _gateRepository;
	private readonly ICameraRepository _cameraRepository;

	public GateController(IGateRepository gateRepository, ICameraRepository cameraRepository)
	{
		_gateRepository = gateRepository;
		_cameraRepository = cameraRepository;
	}

	[HttpPost("[action]")]
	public async ValueTask<PaginationResponseDto<GateListDto>> Get(GateListRequestDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		var result = await _gateRepository.GetList(model, companyId);

		return result;
	}

	[HttpPost("[action]/{gateId}")]
	public async ValueTask<GateDto> Get(Guid gateId)
	{
		var result = await _gateRepository.GetById(gateId);

		return result;
	}

	[HttpPost("[action]")]
	public async Task<List<ItemListDto>> GetItemList()
	{
		Guid companyId = HttpContext.GetCompanyId();

		var res = await _gateRepository.GetItemList(companyId);

		return res;
	}

	[HttpPost("[action]")]
	public async ValueTask<Guid> Create([FromBody] InsertGateDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		var gate = new Gate
		{
			Name = model.Name,
			Description = model.Description,
			CompanyId = companyId,
			InputCameras = model.InputCameras?.Select(id => new Camera { CameraId = id }).ToList(),
			OutputCameras = model.OutputCameras?.Select(id => new Camera { CameraId = id }).ToList()
		};

		_gateRepository.AttachRange(gate.InputCameras);
		_gateRepository.AttachRange(gate.OutputCameras);

		await _gateRepository.AddAsync(gate, CancellationToken.None);

		return gate.GateId;
	}

	[HttpPost("[action]")]
	public async ValueTask<Guid> Update([FromBody] UpdateGateDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		Gate? gate = await _gateRepository.Entities.Include(x => x.InputCameras).Include(x => x.OutputCameras)
			.FirstOrDefaultAsync(x => x.GateId == model.GateId);

		if (gate == null)
		{
			throw new AppException("گیت با این مشخصات یافت نشد", ResponseStatusCode.NotFound.ToValue());
		}

		gate.Name = model.Name;
		gate.Description = model.Description;

		var allCameraIds = model.InputCameras.Concat(model.OutputCameras).Distinct().ToList();

		var allCameras = await _cameraRepository.Entities
			.Where(c => allCameraIds.Contains(c.CameraId))
			.ToListAsync();

		var newInputCameras = allCameras
			.Where(c => model.InputCameras.Contains(c.CameraId))
			.ToList();

		var newOutputCameras = allCameras
			.Where(c => model.OutputCameras.Contains(c.CameraId))
			.ToList();

		gate.InputCameras = newInputCameras;
		gate.OutputCameras = newOutputCameras;

		await _gateRepository.UpdateAsync(gate, CancellationToken.None, clearChangeTracker: false);

		return gate.GateId;
	}

	[HttpDelete("[action]/{id}")]
	public async ValueTask<bool> Delete(Guid id)
	{
		var gate = await _gateRepository.GetByIdAsync(CancellationToken.None, id);
		if (gate == null)
			throw new AppException(ResponseStatusCode.NotFound.ToDisplayName(), ResponseStatusCode.NotFound.ToValue());

		await _gateRepository.DeleteAsync(gate, CancellationToken.None);

		return true;
	}
}
