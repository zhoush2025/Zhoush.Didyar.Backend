using Didyar.Application.Repositories.Core;
using Didyar.Domain.DTOs.Shared;
using Didyar.Infrastructure.Implementations.Core;
using Didyar.WebAPI.Attributes;
using Microsoft.AspNetCore.Mvc;

namespace Didyar.WebAPI.Controllers;

[Route("[controller]")]
[ApiController]
[JwtAuthorize]
public class PlaqueTypeController : ControllerBase
{
	private readonly IPlaqueTypeRepository _plaqueTypeRepository;

	public PlaqueTypeController(IPlaqueTypeRepository plaqueTypeRepository)
	{
		_plaqueTypeRepository = plaqueTypeRepository;
	}

	[HttpGet("[action]")]
	public async Task<List<ItemListDto>> GetItemList()
	{
		var res = await _plaqueTypeRepository.GetItemList();

		return res;
	}
}
