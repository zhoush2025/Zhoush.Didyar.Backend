using Didyar.Application.Repositories.Core;
using Didyar.Domain.DTOs.Shared;
using Didyar.Infrastructure.Implementations.Core;
using Didyar.WebAPI.Attributes;
using Didyar.WebAPI.Utils;
using Microsoft.AspNetCore.Mvc;

namespace Didyar.WebAPI.Controllers;

[Route("[controller]")]
[ApiController]
[JwtAuthorize]
public class ProvinceController : ControllerBase
{
	private readonly IProvinceRepository _provinceRepository;

	public ProvinceController(IProvinceRepository provinceRepository)
	{
		_provinceRepository = provinceRepository;
	}

	[HttpGet("[action]")]
	public async Task<List<ItemListDto>> GetItemList()
	{
		var res = await _provinceRepository.GetItemList();

		return res;
	}
}
