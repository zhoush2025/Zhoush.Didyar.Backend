using Didyar.Application.Repositories.Data;
using Didyar.Domain.DTOs.Data.DetectionEvents;
using Didyar.Domain.DTOs.Data.FaceRecognitions;
using Didyar.Domain.DTOs.Shared;
using Didyar.Infrastructure.Implementations.Data;
using Didyar.WebAPI.Attributes;
using Didyar.WebAPI.Utils;
using Microsoft.AspNetCore.Mvc;

namespace Didyar.WebAPI.Controllers;

[Route("[controller]")]
[ApiController]
[JwtAuthorize]
public class DetectionEventController : ControllerBase
{
	private readonly IDetectionEventRepository _detectionEventRepository;

	public DetectionEventController(IDetectionEventRepository detectionEventRepository)
	{
		_detectionEventRepository = detectionEventRepository;
	}

	[HttpPost("[action]")]
	public async ValueTask<PaginationResponseDto<GetDetectionEventListDto>> Get(GetDetectionEventListRequestDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();
		Guid userId = HttpContext.GetUserId();

		var result = await _detectionEventRepository.GetList(model, companyId, userId);

		return result;
	}
}
