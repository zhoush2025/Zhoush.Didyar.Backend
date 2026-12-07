using Didyar.Application.Constants;
using Didyar.Application.ExtensionMethods;
using Didyar.Application.Repositories.Tozin;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.DTOs.Tozin.Weighings;
using Didyar.Domain.Enums;
using Didyar.WebAPI.Attributes;
using Didyar.WebAPI.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace Didyar.WebAPI.Controllers;

[Route("[controller]")]
[ApiController]
[JwtAuthorize]
public class WeighingController : ControllerBase
{
	private const int MaxSyncItems = 50;
	private const int MaxImageBytes = 3 * 1024 * 1024;
	private const int MaxReserveCount = 200;

	private readonly IWeighingRepository _weighingRepository;
	private readonly IWeighingPassRepository _weighingPassRepository;
	private readonly IWebHostEnvironment _env;
	private readonly ILogger<WeighingController> _logger;

	public WeighingController(IWeighingRepository weighingRepository, IWeighingPassRepository weighingPassRepository, IWebHostEnvironment env, ILogger<WeighingController> logger)
	{
		_weighingRepository = weighingRepository;
		_weighingPassRepository = weighingPassRepository;
		_env = env;
		_logger = logger;
	}

	#region Windows App

	[HttpPost("[action]")]
	public async ValueTask<WeighingSyncResponse> Sync([FromBody] WeighingSyncRequest model)
	{
		Guid companyId = HttpContext.GetCompanyId();
		Guid userId = HttpContext.GetUserId();

		if (model.DeviceId == Guid.Empty)
			throw new AppException("شناسه‌ی دستگاه ارسال نشده است", ResponseStatusCode.BadRequest.ToValue());

		if (model.Items == null || model.Items.Count == 0 || model.Items.Count > MaxSyncItems)
			throw new AppException($"تعداد آیتم‌های ارسالی باید بین 1 تا {MaxSyncItems} باشد", ResponseStatusCode.BadRequest.ToValue());

		var response = new WeighingSyncResponse();

		// ترتیبی پردازش می‌شود چون DbContext هم‌زمان قابل‌استفاده نیست
		foreach (var item in model.Items)
		{
			try
			{
				var result = await _weighingRepository.Sync(item, model.DeviceId, companyId, userId);
				response.Results.Add(result);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Weighing sync failed for {WeighingId}", item.WeighingId);

				response.Results.Add(new WeighingSyncResult()
				{
					WeighingId = item.WeighingId,
					Result = WeighingSyncResultStatus.Rejected,
					ErrorCode = "ServerError",
					ErrorMessage = "خطای داخلی سرور در ثبت این توزین"
				});
			}
		}

		return response;
	}

	[HttpPost("[action]")]
	public async ValueTask<GetWeighingChangesResponse> GetChanges([FromBody] GetWeighingChangesRequest model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		var result = await _weighingRepository.GetChanges(model, companyId);

		return result;
	}

	[HttpPost("[action]")]
	[RequestSizeLimit(4 * 1024 * 1024)]
	public async ValueTask<bool> UploadPassImage([FromBody] UploadPassImageRequest model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		var pass = await _weighingPassRepository.Entities
			.FirstOrDefaultAsync(x => x.WeighingPassId == model.PassId &&
									  x.WeighingId == model.WeighingId &&
									  x.Weighing.CompanyId == companyId);

		if (pass == null)
			throw new AppException("وزن‌گیری با این مشخصات یافت نشد", ResponseStatusCode.NotFound.ToValue());

		if (string.IsNullOrWhiteSpace(model.ImageBase64))
			throw new AppException("تصویر ارسال نشده است", ResponseStatusCode.BadRequest.ToValue());

		byte[] imageBytes;
		try
		{
			var base64Data = Regex.Replace(model.ImageBase64, @"^data:image\/[a-zA-Z]+;base64,", string.Empty);
			imageBytes = Convert.FromBase64String(base64Data);
		}
		catch (FormatException)
		{
			throw new AppException("فرمت تصویر معتبر نیست", ResponseStatusCode.BadRequest.ToValue());
		}

		if (imageBytes.Length == 0 || imageBytes.Length > MaxImageBytes)
			throw new AppException("حجم تصویر بیش از حد مجاز است", ResponseStatusCode.BadRequest.ToValue());

		// فقط JPEG
		if (imageBytes.Length < 3 || imageBytes[0] != 0xFF || imageBytes[1] != 0xD8)
			throw new AppException("فقط تصویر JPEG پذیرفته می‌شود", ResponseStatusCode.BadRequest.ToValue());

		var imagePath = Path.Combine("weighing-images", companyId.ToString(), model.WeighingId.ToString(), $"{model.PassId}.jpg");
		var fullPath = Path.Combine(_env.WebRootPath, imagePath);

		Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

		// ارسال مجدد، تصویر را بازنویسی می‌کند
		await System.IO.File.WriteAllBytesAsync(fullPath, imageBytes);

		pass.ImageAddress = imagePath.Replace("\\", "/");
		pass.HasImage = true;

		await _weighingPassRepository.UpdateAsync(pass, CancellationToken.None, clearChangeTracker: false);

		return true;
	}

	[HttpGet("[action]/{passId}")]
	public async ValueTask<string> GetPassImage(Guid passId)
	{
		Guid companyId = HttpContext.GetCompanyId();

		var pass = await _weighingPassRepository.TableNoTracking
			.FirstOrDefaultAsync(x => x.WeighingPassId == passId && x.Weighing.CompanyId == companyId);

		if (pass == null || string.IsNullOrEmpty(pass.ImageAddress))
			throw new AppException(ResponseStatusCode.NotFound.ToDisplayName(), ResponseStatusCode.NotFound.ToValue());

		var fullPath = Path.Combine(_env.WebRootPath, pass.ImageAddress);

		if (!System.IO.File.Exists(fullPath))
			throw new AppException(ResponseStatusCode.NotFound.ToDisplayName(), ResponseStatusCode.NotFound.ToValue());

		var bytes = await System.IO.File.ReadAllBytesAsync(fullPath);

		return Convert.ToBase64String(bytes);
	}

	#endregion

	#region Web Reports

	[HttpPost("[action]")]
	public async ValueTask<PaginationResponseDto<WeighingDto>> Get(WeighingListRequestDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		var result = await _weighingRepository.GetList(model, companyId);

		return result;
	}

	[HttpGet("[action]/{weighingId}")]
	public async ValueTask<WeighingDto> GetById(Guid weighingId)
	{
		Guid companyId = HttpContext.GetCompanyId();

		var result = await _weighingRepository.GetById(weighingId, companyId);

		if (result == null)
			throw new AppException("توزین با این مشخصات یافت نشد", ResponseStatusCode.NotFound.ToValue());

		return result;
	}

	[HttpPost("[action]")]
	public async ValueTask<List<WeighingSummaryRow>> GetSummary([FromBody] WeighingSummaryRequestDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		var result = await _weighingRepository.GetSummary(model, companyId);

		return result;
	}

	#endregion

	[HttpPost("[action]")]
	public async ValueTask<ReceiptNumberRangeDto> ReserveReceiptNumbers([FromBody] ReserveReceiptNumbersRequest model)
	{
		Guid companyId = HttpContext.GetCompanyId();

		if (model.Count < 1)
			throw new AppException("تعداد نامعتبر است", ResponseStatusCode.BadRequest.ToValue());

		var count = Math.Min(model.Count, MaxReserveCount);

		return await _weighingRepository.ReserveReceiptNumbers(count, companyId);
	}
}