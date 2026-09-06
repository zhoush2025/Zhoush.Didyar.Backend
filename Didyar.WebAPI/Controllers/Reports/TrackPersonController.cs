using Didyar.Application.Repositories.Data;
using Didyar.Domain.DTOs.Data.TrackPersons;
using Didyar.Domain.DTOs.Identity.Persons;
using Didyar.Domain.DTOs.Shared;
using Didyar.WebAPI.Attributes;
using Microsoft.AspNetCore.Mvc;

namespace Didyar.WebAPI.Controllers.Reports;

[Route("Report/[controller]")]
[ApiController]
[JwtAuthorize]
public class TrackPersonController : ControllerBase
{
	//private readonly ITrackPersonRepository _trackPersonRepositroy;

	//public TrackPersonController(ITrackPersonRepository trackPersonRepositroy)
	//{
	//	_trackPersonRepositroy = trackPersonRepositroy;
	//}

	//[HttpPost("[action]")]
	//public async ValueTask<PaginationResponseDto<TrackPersonReportDto>> GetReport(TrackPersonReportRequestDto model)
	//{
	//	var result = await _trackPersonRepositroy.GetReport(model);

	//	return result;
	//}
}
