using Didyar.Application.Repositories.Identitty;
using Didyar.Domain.DTOs.Core.Cameras;
using Didyar.Domain.DTOs.Shared;
using Didyar.WebAPI.Attributes;
using Didyar.WebAPI.Utils;
using Microsoft.AspNetCore.Mvc;

namespace Didyar.WebAPI.Controllers;

[Route("[controller]")]
[ApiController]
[JwtAuthorize]
public class CompanyController : ControllerBase
{
	private readonly ICompanyRepository _companyRepository;

	public CompanyController(ICompanyRepository companyRepository)
	{
		_companyRepository = companyRepository;
	}

	[HttpGet("[action]")]
	public async Task<List<ItemListDto>> GetItemList()
	{
		Guid companyId = HttpContext.GetCompanyId();

		var res = await _companyRepository.GetItemList();

		return res;
	}
}
