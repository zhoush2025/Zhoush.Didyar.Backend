using Didyar.Application.Constants;
using Didyar.Application.ExtensionMethods;
using Didyar.Application.Repositories.Identitty;
using Didyar.Domain.DTOs.Identity.Account;
using Didyar.Domain.DTOs.Identity.Users;
using Didyar.Domain.Entities.Identity;
using Didyar.Domain.Enums;
using Didyar.WebAPI.Attributes;
using Didyar.WebAPI.Utils;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Stimulsoft.Report;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Didyar.WebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class AccountController : ControllerBase
{
	private readonly IUserRepository _userRepository;
	private readonly UserManager<User> _userManager;
	private readonly RoleManager<Role> _roleManager;
	private readonly IConfiguration _configuration;
	private readonly IWebHostEnvironment _environment;

	public AccountController(UserManager<User> userManager, IConfiguration configuration, RoleManager<Role> roleManager, IUserRepository userRepository, IWebHostEnvironment environment)
	{
		_userManager = userManager;
		_configuration = configuration;
		_roleManager = roleManager;
		_userRepository = userRepository;
		_environment = environment;
	}

	[HttpGet("[action]")]
	public IActionResult Test()
	{
		return Redirect("https://google.com");
	}

	[HttpPost("[action]")]
	public async ValueTask<LoginUserResultDto> Login([FromBody] LoginUserDto model)
	{
		User? user = await _userManager.FindByNameAsync(model.Username);

		if (user == null)
		{
			throw new AppException("کاربری با این مشخصات یافت نشد", ResponseStatusCode.NotFound.ToValue());
		}

		bool isPasswordCorrect = await _userManager.CheckPasswordAsync(user, model.Password);

		if (!isPasswordCorrect)
		{
			throw new AppException("کاربری با این مشخصات یافت نشد", ResponseStatusCode.NotFound.ToValue());
		}

		_ = int.TryParse(_configuration["JWT:RefreshTokenValidityInDays"], out int refreshTokenValidityInDays);

		var authClaims = new List<Claim>
				{
					new Claim(ClaimTypes.Name, user.UserName),
					new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
					new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
					new Claim("RefreshTokenValidTime",DateTime.Now.AddDays(refreshTokenValidityInDays).ToString()),
				};

		var token = TokenManager.GenerateJwtToken(authClaims, _configuration);
		var refreshToken = TokenManager.GenerateRefreshToken();

		user.RefreshToken = refreshToken;
		user.RefreshTokenExpiryTime = DateTime.Now.AddDays(refreshTokenValidityInDays);

		await _userManager.UpdateAsync(user);

		var userInfo = await _userRepository.GetUserInfo(user.Id);

		var result = new LoginUserResultDto()
		{
			RefreshToken = refreshToken,
			Token = token,
			UserInfo = userInfo,
		};

		return result;
	}

	[HttpPost("[action]")]
	public async Task<IActionResult> RefreshToken([FromBody] TokenDto tokenModel)
	{
		if (tokenModel is null)
		{
			throw new AppException(ResponseStatusCode.BadRequest.ToDisplayName(), ResponseStatusCode.BadRequest.ToValue());
		}

		string? accessToken = tokenModel.Token;
		string? refreshToken = tokenModel.RefreshToken;

		var principal = TokenManager.GetPrincipalFromExpiredToken(accessToken, _configuration);
		if (principal == null)
		{
			throw new AppException(ResponseStatusCode.BadRequest.ToDisplayName(), ResponseStatusCode.BadRequest.ToValue());
		}

		string username = principal.Identity.Name;

		var user = await _userManager.FindByNameAsync(username);

		if (user == null || user.RefreshToken != refreshToken || user.RefreshTokenExpiryTime <= DateTime.Now)
		{
			throw new AppException(ResponseStatusCode.BadRequest.ToDisplayName(), ResponseStatusCode.BadRequest.ToValue());
		}

		var newAccessToken = TokenManager.GenerateJwtToken(principal.Claims.ToList(), _configuration);
		var newRefreshToken = TokenManager.GenerateRefreshToken();

		user.RefreshToken = newRefreshToken;
		await _userManager.UpdateAsync(user);

		return new ObjectResult(new
		{
			token = newAccessToken,
			refreshToken = newRefreshToken
		});
	}

	[HttpPost("[action]/{platform}")]
	[JwtAuthorize]
	public async ValueTask<IEnumerable<UserPermissionDto>> GetUserPermissions(PlatformType platform)
	{
		var userId = HttpContext.GetUserId();

		var result = await _userRepository.GetUserPermissions(userId, platform);

		return result;
	}

	[HttpGet("download")]
	public FileContentResult DownloadPdf()
	{
		var reportPath = Path.Combine(
			_environment.ContentRootPath,
			"wwwroot",
			"Reports",
			"Test.mrt"
		);

		//if (!System.IO.File.Exists(reportPath))
		//	throw Exception;

		var report = new StiReport();

		report.Load(reportPath);

		report.Render(false);

		using var stream = new MemoryStream();

		report.ExportDocument(
			StiExportFormat.Pdf,
			stream
		);

		return File(
			stream.ToArray(),
			"application/pdf",
			"Test.pdf"
		);
	}
}
