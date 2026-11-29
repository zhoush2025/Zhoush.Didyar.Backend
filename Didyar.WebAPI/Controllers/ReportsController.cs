using ClosedXML.Excel;
using Didyar.Application.ExtensionMethods;
using Didyar.Application.Repositories.Identitty;
using Didyar.Application.Repositories.Reports;
using Didyar.Application.Services.Interfaces;
using Didyar.Domain.DTOs.Data.FaceRecognitions;
using Didyar.Domain.DTOs.Reports.Attendances;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.Entities.Shared;
using Didyar.Domain.Enums;
using Didyar.WebAPI.Attributes;
using Didyar.WebAPI.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing.Template;

namespace Didyar.WebAPI.Controllers;


[Route("[controller]")]
[ApiController]
[JwtAuthorize]
public class ReportsController : ControllerBase
{
	private readonly IReportRepository _reportRepository;
	private readonly IWebHostEnvironment _environment;
	private readonly IUserRepository _userRepository;
	private readonly IReportService _reportService;

	public ReportsController(IReportRepository reportRepository, IWebHostEnvironment environment, IUserRepository userRepository, IReportService reportService)
	{
		_reportRepository = reportRepository;
		_environment = environment;
		_userRepository = userRepository;
		_reportService = reportService;
	}

	[HttpPost("[action]")]
	public async ValueTask<List<GetPersonnelAttendanceResponseDto>> GetPersonnelAttendance(GetPersonnelAttendanceRequestDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();
		var result = await _reportRepository.GetPersonnelAttendance(model, companyId);

		return result;
	}

	[HttpPost("[action]")]
	public async ValueTask<List<dynamic>> ExecuteQuery([FromBody] ExecuteReportQueryRequestDto model)
	{
		if (string.IsNullOrWhiteSpace(model.Sql))
			throw new ApplicationException("عبارت SQL نمی‌تواند خالی باشد.");

		var result = await _reportRepository.ExecuteQuery<dynamic>(model.Sql);

		return result;
	}

	[HttpPost("[action]/{outputType}")]
	public async ValueTask<FileStreamResult> GetPersonnelAttendanceFile([FromRoute] FileOutputType outputType, [FromBody] GetPersonnelAttendanceRequestDto model)
	{
		Guid companyId = HttpContext.GetCompanyId();
		Guid userId = HttpContext.GetUserId();

		var result = await _reportRepository.GetPersonnelAttendance(model, companyId);

		var currentUserInfo = await _userRepository.GetUserInfo(userId);

		var reportPath = Path.Combine(
			_environment.ContentRootPath,
			"wwwroot",
			"Reports",
			"Files",
			"PersonnelAttendanceReport.mrt"
		);

		var businessObjects = new Dictionary<string, object>();
		businessObjects.Add("Data", result);

		var parameters = new Dictionary<string, object>();
		parameters.Add("Title", $"گزارش حضور و غیاب پرسنل در تاریخ {model.Date}");
		parameters.Add("Date", DateTime.Now.ToPersianDateOnly());
		parameters.Add("Time", DateTime.Now.ToString("HH:mm"));
		parameters.Add("User", currentUserInfo.FullName);

		var fileName = "";
		Stream? stream = null;
		switch (outputType)
		{
			case FileOutputType.PDF:
				fileName = $"گزارش حضور و غیاب پرسنل-{DateTime.Now.ToString("yyyyMMddHHmmss")}.pdf";

				stream = _reportService.ToPdf(reportPath, parameters, businessObjects);

				return new FileStreamResult(stream, "application/octet-pdf")
				{
					FileDownloadName = fileName
				};
			case FileOutputType.Word:
				fileName = $"گزارش حضور و غیاب پرسنل-{DateTime.Now.ToString("yyyyMMddHHmmss")}.docx";

				stream = _reportService.ToWord(reportPath, parameters, businessObjects);

				return new FileStreamResult(stream, "application/octet-docx")
				{
					FileDownloadName = fileName
				};
			case FileOutputType.Excel:
				fileName = $"گزارش حضور و غیاب پرسنل-{DateTime.Now.ToString("yyyyMMddHHmmss")}.xls";

				stream = _reportService.ToExcel(reportPath, parameters, businessObjects);

				return new FileStreamResult(stream, "application/octet-xls")
				{
					FileDownloadName = fileName
				};
			default:
				throw new ApplicationException("نوع فایل پشتیبانی نمی شود.");
		}
	}
}
