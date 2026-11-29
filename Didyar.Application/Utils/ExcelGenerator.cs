using Azure.Core;
using ClosedXML.Excel;
using Didyar.Application.ExtensionMethods;
using Didyar.Domain.DTOs.Reports.FaceRecognition;
using Didyar.Domain.DTOs.Reports.PlaqueDetection;
using Didyar.Domain.DTOs.Shared;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Text;
using static ClosedXML.Excel.XLConstants;

namespace Didyar.Application.Utils;

public class ExcelGenerator
{
	public async Task<byte[]> ExportPersonnelMovementsToExcelAsync(GetPersonnelMovementRequestDto request, PaginationResponseDto<GetPersonnelMovementResponseDto> result)
	{
		using (var workbook = new XLWorkbook())
		{
			Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

			CreatePivotSummarySheet(workbook, result.Data);

			CreateDetailedDataSheet(workbook, result.Data);

			//CreateStatisticsSheet(workbook, result.Data, request);

			using (var stream = new MemoryStream())
			{
				workbook.SaveAs(stream);
				return stream.ToArray();
			}
		}
	}

	public async Task<byte[]> ExportPlaqueMovementsToExcelAsync(
	GetPlaqueMovementRequestDto request,
	PaginationResponseDto<GetPlaqueMovementResponseDto> result)
	{
		using var workbook = new XLWorkbook();

		Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

		CreatePlaqueSummarySheet(workbook, result.Data);
		CreatePlaqueDetailedDataSheet(workbook, result.Data);
		//CreatePlaqueStatisticsSheet(workbook, result.Data, request);

		using var stream = new MemoryStream();

		workbook.SaveAs(stream);

		return stream.ToArray();
	}

	private void CreatePivotSummarySheet(XLWorkbook workbook, List<GetPersonnelMovementResponseDto> data)
	{
		var worksheet = workbook.Worksheets.Add("خلاصه Pivot");

		// تنظیم راست‌چین کامل
		worksheet.RightToLeft = true;
		worksheet.Columns().AdjustToContents();

		// عنوان اصلی
		var titleCell = worksheet.Cell("A1");
		titleCell.Value = "گزارش تجمیعی تردد پرسنل";
		titleCell.Style.Font.Bold = true;
		titleCell.Style.Font.FontSize = 16;
		titleCell.Style.Font.FontColor = XLColor.DarkBlue;
		titleCell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
		titleCell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
		worksheet.Row(1).Height = 30;
		worksheet.Range("A1:H1").Merge();

		// ایجاد داده‌های Pivot
		var pivotData = new List<PivotDataRow>();

		foreach (var person in data)
		{
			foreach (var gate in person.Gates)
			{
				foreach (var day in gate.Days)
				{
					pivotData.Add(new PivotDataRow
					{
						PersonName = person.PersonName,
						GateName = gate.GateName,
						Date = day.Day,
						TotalMinutes = day.TotalPresenceInMinutes,
						TotalHours = Math.Round(day.TotalPresenceInMinutes / 60.0, 2),
						MovementCount = day.Movements.Count
					});
				}
			}
		}

		// هدرهای Pivot Table
		var headers = new[]
		{
			"ردیف", "نام پرسنل", "نام گیت", "تاریخ", "تعداد تردد",
			"مدت حضور (دقیقه)", "مدت حضور (ساعت)", "وضعیت"
		};

		for (int i = 0; i < headers.Length; i++)
		{
			var cell = worksheet.Cell(3, i + 1);
			cell.Value = headers[i];
			cell.Style.Font.Bold = true;
			cell.Style.Font.FontSize = 11;
			cell.Style.Fill.BackgroundColor = XLColor.FromArgb(79, 129, 189);
			cell.Style.Font.FontColor = XLColor.White;
			cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
			cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
		}

		// پر کردن داده‌ها
		int row = 4;
		int counter = 1;

		foreach (var item in pivotData)
		{
			worksheet.Cell(row, 1).Value = counter++;
			worksheet.Cell(row, 2).Value = item.PersonName;
			worksheet.Cell(row, 3).Value = item.GateName;
			worksheet.Cell(row, 4).Value = item.Date;
			worksheet.Cell(row, 5).Value = item.MovementCount;
			worksheet.Cell(row, 6).Value = item.TotalMinutes;
			worksheet.Cell(row, 7).Value = item.TotalHours;

			// وضعیت حضور
			var statusCell = worksheet.Cell(row, 8);
			statusCell.Value = GetPresenceStatus(item.TotalMinutes);
			statusCell.Style.Font.FontColor = GetStatusColor(item.TotalMinutes);

			// استایل ردیف
			for (int col = 1; col <= 8; col++)
			{
				var currentCell = worksheet.Cell(row, col);
				currentCell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
				currentCell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

				if (row % 2 == 0)
				{
					currentCell.Style.Fill.BackgroundColor = XLColor.FromArgb(242, 242, 242);
				}
			}

			row++;
		}

		// ایجاد Pivot Table واقعی
		CreateActualPivotTable(worksheet, pivotData, row);

		// تنظیم عرض ستون‌ها
		worksheet.Column(1).Width = 8;
		worksheet.Column(2).Width = 25;
		worksheet.Column(3).Width = 20;
		worksheet.Column(4).Width = 15;
		worksheet.Column(5).Width = 12;
		worksheet.Column(6).Width = 18;
		worksheet.Column(7).Width = 18;
		worksheet.Column(8).Width = 15;

		worksheet.Columns().AdjustToContents();

		// فریز کردن هدرها
		//worksheet.SheetView.FreezeRows(3);
	}

	private void CreateActualPivotTable(IXLWorksheet worksheet, List<PivotDataRow> data, int startRow)
	{
		startRow += 3; // فاصله از داده‌های اصلی

		// عنوان Pivot Table
		var pivotTitle = worksheet.Cell(startRow, 1);
		pivotTitle.Value = "خلاصه بر اساس پرسنل و گیت";
		pivotTitle.Style.Font.Bold = true;
		pivotTitle.Style.Font.FontSize = 14;
		pivotTitle.Style.Font.FontColor = XLColor.DarkGreen;
		pivotTitle.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
		pivotTitle.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
		worksheet.Range($"A{startRow}:H{startRow}").Merge();
		worksheet.Row(startRow).Height = 30;
		startRow++;

		// ایجاد داده‌های تجمیعی برای Pivot
		var pivotSummary = data
			.GroupBy(x => new { x.PersonName, x.GateName })
			.Select(g => new
			{
				PersonName = g.Key.PersonName,
				GateName = g.Key.GateName,
				TotalDays = g.Count(),
				TotalMovements = g.Sum(x => x.MovementCount),
				TotalMinutes = g.Sum(x => x.TotalMinutes),
				TotalHours = g.Sum(x => x.TotalHours),
				AverageDailyMinutes = g.Average(x => x.TotalMinutes)
			})
			.OrderBy(x => x.PersonName)
			.ThenBy(x => x.GateName)
			.ToList();

		// هدرهای Pivot Summary
		var pivotHeaders = new[]
		{
			"نام پرسنل", "نام گیت", "تعداد روزها", "کل ترددها",
			"کل دقیقه", "کل ساعت", "میانگین روزانه (دقیقه)"
		};

		for (int i = 0; i < pivotHeaders.Length; i++)
		{
			var cell = worksheet.Cell(startRow, i + 1);
			cell.Value = pivotHeaders[i];
			cell.Style.Font.Bold = true;
			cell.Style.Font.FontSize = 11;
			cell.Style.Fill.BackgroundColor = XLColor.FromArgb(84, 130, 53);
			cell.Style.Font.FontColor = XLColor.White;
			cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
			cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
		}

		startRow++;

		// پر کردن Pivot Summary
		foreach (var item in pivotSummary)
		{
			worksheet.Cell(startRow, 1).Value = item.PersonName;
			worksheet.Cell(startRow, 2).Value = item.GateName;
			worksheet.Cell(startRow, 3).Value = item.TotalDays;
			worksheet.Cell(startRow, 4).Value = item.TotalMovements;
			worksheet.Cell(startRow, 5).Value = item.TotalMinutes;
			worksheet.Cell(startRow, 6).Value = Math.Round(item.TotalHours, 2);
			worksheet.Cell(startRow, 7).Value = Math.Round(item.AverageDailyMinutes, 1);

			// استایل ردیف
			for (int col = 1; col <= 7; col++)
			{
				var cell = worksheet.Cell(startRow, col);
				cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
				cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

				if (startRow % 2 == 0)
				{
					cell.Style.Fill.BackgroundColor = XLColor.FromArgb(235, 241, 222);
				}
				else
				{
					cell.Style.Fill.BackgroundColor = XLColor.FromArgb(217, 225, 242);
				}
			}

			startRow++;
		}

		// ایجاد Pivot بر اساس تاریخ
		CreateDateBasedPivot(worksheet, data, startRow + 2);
	}

	private void CreateDateBasedPivot(IXLWorksheet worksheet, List<PivotDataRow> data, int startRow)
	{
		var datePivotTitle = worksheet.Cell(startRow, 1);
		datePivotTitle.Value = "خلاصه بر اساس تاریخ";
		datePivotTitle.Style.Font.Bold = true;
		datePivotTitle.Style.Font.FontSize = 14;
		datePivotTitle.Style.Font.FontColor = XLColor.DarkPastelPurple;
		datePivotTitle.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
		datePivotTitle.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
		worksheet.Range($"A{startRow}:H{startRow}").Merge();
		worksheet.Row(startRow).Height = 30;

		startRow++;

		var dateSummary = data
			.GroupBy(x => x.Date)
			.Select(g => new
			{
				Date = g.Key,
				TotalPersons = g.Select(x => x.PersonName).Distinct().Count(),
				TotalGates = g.Select(x => x.GateName).Distinct().Count(),
				TotalMovements = g.Sum(x => x.MovementCount),
				TotalMinutes = g.Sum(x => x.TotalMinutes),
				AverageMinutesPerPerson = g.Sum(x => x.TotalMinutes) / g.Select(x => x.PersonName).Distinct().Count()
			})
			.OrderBy(x => x.Date)
			.ToList();

		var dateHeaders = new[]
		{
			"تاریخ", "تعداد پرسنل", "تعداد گیت‌ها", "کل ترددها",
			"کل دقیقه", "میانگین دقیقه به ازای هر پرسنل"
		};

		for (int i = 0; i < dateHeaders.Length; i++)
		{
			var cell = worksheet.Cell(startRow, i + 1);
			cell.Value = dateHeaders[i];
			cell.Style.Font.Bold = true;
			cell.Style.Font.FontSize = 11;
			cell.Style.Fill.BackgroundColor = XLColor.FromArgb(149, 55, 53);
			cell.Style.Font.FontColor = XLColor.White;
			cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
			cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
		}

		startRow++;

		foreach (var item in dateSummary)
		{
			worksheet.Cell(startRow, 1).Value = item.Date;
			worksheet.Cell(startRow, 2).Value = item.TotalPersons;
			worksheet.Cell(startRow, 3).Value = item.TotalGates;
			worksheet.Cell(startRow, 4).Value = item.TotalMovements;
			worksheet.Cell(startRow, 5).Value = item.TotalMinutes;
			worksheet.Cell(startRow, 6).Value = item.AverageMinutesPerPerson;

			for (int col = 1; col <= 6; col++)
			{
				var cell = worksheet.Cell(startRow, col);
				cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
				cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
				cell.Style.Fill.BackgroundColor = XLColor.FromArgb(252, 228, 214);
			}

			startRow++;
		}
	}

	private void CreateDetailedDataSheet(XLWorkbook workbook, List<GetPersonnelMovementResponseDto> data)
	{
		var worksheet = workbook.Worksheets.Add("داده‌های جزئی");
		worksheet.RightToLeft = true;

		// عنوان
		worksheet.Cell("A1").Value = "داده‌های جزئی تردد پرسنل";
		worksheet.Range("A1:J1").Merge();
		worksheet.Cell("A1").Style.Font.Bold = true;
		worksheet.Cell("A1").Style.Font.FontSize = 16;
		worksheet.Cell("A1").Style.Font.FontColor = XLColor.DarkBlue;
		worksheet.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

		// هدرهای جزئی
		var detailedHeaders = new[]
		{
			"ردیف", "نام پرسنل", "گیت", "تاریخ", "زمان ورود", "زمان خروج",
			"مدت (دقیقه)", "مدت (ساعت)", "نوع تردد", "وضعیت"
		};

		for (int i = 0; i < detailedHeaders.Length; i++)
		{
			var headerCell = worksheet.Cell(3, i + 1);
			headerCell.Value = detailedHeaders[i];
			headerCell.Style.Font.Bold = true;
			headerCell.Style.Font.FontSize = 11;
			headerCell.Style.Font.FontColor = XLColor.White;
			headerCell.Style.Fill.BackgroundColor = XLColor.FromArgb(59, 89, 152); // آبی مدرن
			headerCell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
			headerCell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
			headerCell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
			headerCell.Style.Border.OutsideBorderColor = XLColor.FromArgb(40, 60, 120);
			worksheet.Row(i + 1).Height = 20;
			//worksheet.Cell(3, i + 1).Style.ApplyStyle(GetHeaderStyle());
		}

		int row = 4;
		int counter = 1;

		foreach (var person in data)
		{
			foreach (var gate in person.Gates)
			{
				foreach (var day in gate.Days)
				{
					foreach (var movement in day.Movements)
					{
						worksheet.Cell(row, 1).Value = counter++;
						worksheet.Cell(row, 2).Value = person.PersonName;
						worksheet.Cell(row, 3).Value = gate.GateName;
						worksheet.Cell(row, 4).Value = day.Day;
						worksheet.Cell(row, 5).Value = movement.EnterTime;
						worksheet.Cell(row, 6).Value = movement.ExitTime ?? "---";

						var duration = CalculateMovementDuration(movement);
						worksheet.Cell(row, 7).Value = duration.TotalMinutes;
						worksheet.Cell(row, 8).Value = Math.Round(duration.TotalHours, 2);

						worksheet.Cell(row, 9).Value = movement.ExitTime == null ? "ورود" : "کامل";
						worksheet.Cell(row, 10).Value = GetMovementStatus(movement);

						// استایل‌دهی
						for (int col = 1; col <= 10; col++)
						{
							worksheet.Cell(row, col).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
							worksheet.Cell(row, col).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

							if (row % 2 == 0)
							{
								worksheet.Cell(row, col).Style.Fill.BackgroundColor = XLColor.FromArgb(242, 242, 242);
							}
						}

						row++;
					}
				}
			}
		}

		worksheet.Columns().AdjustToContents();
		//worksheet.SheetView.FreezeRows(3);
	}

	private void CreateStatisticsSheet(XLWorkbook workbook, List<GetPersonnelMovementResponseDto> data, GetPersonnelMovementRequestDto request)
	{
		var worksheet = workbook.Worksheets.Add("آمار و نمودارها");
		worksheet.RightToLeft = true;

		// آمار کلی
		worksheet.Cell("A1").Value = "آمار کلی گزارش";
		worksheet.Range("A1:D1").Merge();
		worksheet.Cell("A1").Style.Font.Bold = true;
		worksheet.Cell("A1").Style.Font.FontSize = 14;
		worksheet.Cell("A1").Style.Font.FontColor = XLColor.DarkRed;

		var totalPersons = data.Count;
		var totalGates = data.SelectMany(p => p.Gates).Select(g => g.GateId).Distinct().Count();
		var totalDays = data.SelectMany(p => p.Gates).SelectMany(g => g.Days).Count();
		var totalMovements = data.SelectMany(p => p.Gates).SelectMany(g => g.Days).Sum(d => d.Movements.Count);
		var totalMinutes = data.SelectMany(p => p.Gates).SelectMany(g => g.Days).Sum(d => d.TotalPresenceInMinutes);

		var stats = new[]
		{
			("تعداد کل پرسنل", totalPersons.ToString()),
			("تعداد کل گیت‌ها", totalGates.ToString()),
			("تعداد کل روزها", totalDays.ToString()),
			("تعداد کل ترددها", totalMovements.ToString()),
			("مجموع مدت حضور (ساعت)", Math.Round(totalMinutes / 60.0, 1).ToString()),
			("میانگین حضور روزانه (دقیقه)", totalDays > 0 ? Math.Round(totalMinutes / (double)totalDays, 1).ToString() : "0")
		};

		for (int i = 0; i < stats.Length; i++)
		{
			worksheet.Cell(i + 3, 1).Value = stats[i].Item1;
			worksheet.Cell(i + 3, 2).Value = stats[i].Item2;
		}

		// اطلاعات فیلتر
		worksheet.Cell("A12").Value = "اطلاعات فیلتر";
		worksheet.Range("A12:B12").Merge();
		worksheet.Cell("A12").Style.Font.Bold = true;

		worksheet.Cell(13, 1).Value = "بازه زمانی";
		worksheet.Cell(13, 2).Value = $"{request.FromDate:yyyy/MM/dd} تا {request.FromDate:yyyy/MM/dd}";

		worksheet.Cell(14, 1).Value = "تاریخ تولید";
		worksheet.Cell(14, 2).Value = DateTime.Now.ToString("yyyy/MM/dd HH:mm");

		worksheet.Columns().AdjustToContents();
	}

	private void CreatePlaqueSummarySheet(XLWorkbook workbook, List<GetPlaqueMovementResponseDto> data)
	{
		var worksheet = workbook.Worksheets.Add("خلاصه تردد پلاک‌ها");
		worksheet.RightToLeft = true;

		worksheet.Cell("A1").Value = "گزارش تجمیعی تردد پلاک‌ها";
		worksheet.Range("A1:H1").Merge();

		var title = worksheet.Cell("A1");
		title.Style.Font.Bold = true;
		title.Style.Font.FontSize = 16;
		title.Style.Font.FontColor = XLColor.DarkBlue;
		title.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

		worksheet.Row(1).Height = 30;

		var headers = new[]
		{
			"ردیف",
			"شماره پلاک",
			"نام راننده",
			"نام گیت",
			"تاریخ",
			"تعداد تردد",
			"مدت حضور",
			"وضعیت"
		};

		for (int i = 0; i < headers.Length; i++)
		{
			var cell = worksheet.Cell(3, i + 1);
			cell.Value = headers[i];

			cell.Style.Font.Bold = true;
			cell.Style.Font.FontColor = XLColor.White;
			cell.Style.Fill.BackgroundColor = XLColor.FromArgb(79, 129, 189);
			cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
			cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
		}

		int row = 4;
		int counter = 1;

		foreach (var plaque in data)
		{
			foreach (var gate in plaque.Gates)
			{
				foreach (var day in gate.Days)
				{
					var middleLetter = MapPlateLetter(Convert.ToString(plaque.P2));

					worksheet.Cell(row, 1).Value = counter++;
					worksheet.Cell(row, 2).Value = $"{plaque.P1} {middleLetter} {plaque.P3} ایران {plaque.P4}";
					worksheet.Cell(row, 3).Value = plaque.PersonName ?? "---";
					worksheet.Cell(row, 4).Value = gate.GateName;
					worksheet.Cell(row, 5).Value = day.Day;
					worksheet.Cell(row, 6).Value = day.Movements.Count;
					worksheet.Cell(row, 7).Value = FormatDuration(day.TotalPresenceInMinutes);

					var statusCell = worksheet.Cell(row, 8);
					statusCell.Value = GetPresenceStatus(day.TotalPresenceInMinutes);
					statusCell.Style.Font.FontColor =
						GetStatusColor(day.TotalPresenceInMinutes);

					for (int col = 1; col <= 8; col++)
					{
						var cell = worksheet.Cell(row, col);

						cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
						cell.Style.Alignment.Horizontal =
							XLAlignmentHorizontalValues.Center;

						if (row % 2 == 0)
							cell.Style.Fill.BackgroundColor =
								XLColor.FromArgb(242, 242, 242);
					}

					worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
					worksheet.Cell(row, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
					worksheet.Cell(row, 2).Style.Alignment.ReadingOrder = XLAlignmentReadingOrderValues.RightToLeft;
					worksheet.Cell(row, 2).Style.Fill.BackgroundColor = GetPlateBackgroundColor(plaque.P2);
					worksheet.Cell(row, 2).Style.Font.FontColor = GetPlateTextColor(plaque.P2);

					worksheet.Cell(row, 7).Style.Alignment.ReadingOrder = XLAlignmentReadingOrderValues.RightToLeft;

					row++;
				}
			}
		}

		worksheet.Column(1).Width = 8;
		worksheet.Column(2).Width = 20;
		worksheet.Column(3).Width = 12;
		worksheet.Column(4).Width = 12;
		worksheet.Column(5).Width = 12;
		worksheet.Column(6).Width = 12;
		worksheet.Column(7).Width = 22;
		worksheet.Column(8).Width = 20;
		//worksheet.Column(9).Width = 15;
		//worksheet.Column(10).Width = 13;
		//worksheet.Column(11).Width = 20;
		//worksheet.Column(12).Width = 20;
		//worksheet.Column(13).Width = 15;

		worksheet.SheetView.FreezeRows(3);
	}

	private void CreatePlaqueDetailedDataSheet(XLWorkbook workbook, List<GetPlaqueMovementResponseDto> data)
	{
		var worksheet = workbook.Worksheets.Add("جزئیات تردد پلاک‌ها");
		worksheet.RightToLeft = true;

		worksheet.Cell("A1").Value = "جزئیات تردد پلاک‌ها";
		worksheet.Range("A1:M1").Merge();

		worksheet.Cell("A1").Style.Font.Bold = true;
		worksheet.Cell("A1").Style.Font.FontSize = 16;
		worksheet.Cell("A1").Style.Font.FontColor = XLColor.DarkBlue;
		worksheet.Cell("A1").Style.Alignment.Horizontal =
			XLAlignmentHorizontalValues.Center;

		var headers = new[]
			{
			"ردیف",
			"شماره پلاک",
			"بخش اول",
			"بخش دوم",
			"بخش سوم",
			"بخش چهارم",
			"نام راننده",
			"نام گیت",
			"تاریخ",
			"ساعت ورود",
			"ساعت خروج",
			"مدت تردد",
			"وضعیت"
			};

		for (int i = 0; i < headers.Length; i++)
		{
			var cell = worksheet.Cell(3, i + 1);
			cell.Value = headers[i];

			cell.Style.Font.Bold = true;
			cell.Style.Font.FontColor = XLColor.White;
			cell.Style.Fill.BackgroundColor = XLColor.FromArgb(59, 89, 152);
			cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
			cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
		}

		int row = 4;
		int counter = 1;

		foreach (var plaque in data)
		{
			foreach (var gate in plaque.Gates)
			{
				foreach (var day in gate.Days)
				{
					foreach (var movement in day.Movements)
					{
						var duration = CalculateMovementDuration(movement);

						var middleLetter = MapPlateLetter(Convert.ToString(plaque.P2));

						worksheet.Cell(row, 1).Value = counter++;
						worksheet.Cell(row, 2).Value = $"{plaque.P1} {middleLetter} {plaque.P3} ایران {plaque.P4}";
						worksheet.Cell(row, 3).Value = Convert.ToString(plaque.P1);
						worksheet.Cell(row, 4).Value = Convert.ToString(middleLetter);
						worksheet.Cell(row, 5).Value = Convert.ToString(plaque.P3);
						worksheet.Cell(row, 6).Value = Convert.ToString(plaque.P4);
						worksheet.Cell(row, 7).Value = plaque.PersonName ?? "---";
						worksheet.Cell(row, 8).Value = gate.GateName;
						worksheet.Cell(row, 9).Value = day.Day;
						worksheet.Cell(row, 10).Value = movement.EnterTime;
						worksheet.Cell(row, 11).Value = movement.ExitTime ?? "---";
						worksheet.Cell(row, 12).Value = FormatDuration(Convert.ToInt32(duration.TotalMinutes));
						worksheet.Cell(row, 13).Value =
							movement.ExitTime == null ? "ناتمام" : "کامل";

						for (int col = 1; col <= 13; col++)
						{
							var cell = worksheet.Cell(row, col);

							cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
							cell.Style.Alignment.Horizontal =
								XLAlignmentHorizontalValues.Center;

							if (row % 2 == 0)
								cell.Style.Fill.BackgroundColor =
									XLColor.FromArgb(242, 242, 242);
						}

						worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
						worksheet.Cell(row, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
						worksheet.Cell(row, 2).Style.Alignment.ReadingOrder = XLAlignmentReadingOrderValues.RightToLeft;
						worksheet.Cell(row, 2).Style.Alignment.ReadingOrder = XLAlignmentReadingOrderValues.RightToLeft;
						worksheet.Cell(row, 2).Style.Fill.BackgroundColor = GetPlateBackgroundColor(plaque.P2);
						worksheet.Cell(row, 2).Style.Font.FontColor = GetPlateTextColor(plaque.P2);

						worksheet.Cell(row, 12).Style.Alignment.ReadingOrder = XLAlignmentReadingOrderValues.RightToLeft;


						worksheet.Cell(row, 3).Style.Fill.BackgroundColor = GetPlateBackgroundColor(plaque.P2);
						worksheet.Cell(row, 4).Style.Fill.BackgroundColor = GetPlateBackgroundColor(plaque.P2);
						worksheet.Cell(row, 5).Style.Fill.BackgroundColor = GetPlateBackgroundColor(plaque.P2);
						worksheet.Cell(row, 6).Style.Fill.BackgroundColor = GetPlateBackgroundColor(plaque.P2);
						worksheet.Cell(row, 3).Style.Font.FontColor = GetPlateTextColor(plaque.P2);
						worksheet.Cell(row, 4).Style.Font.FontColor = GetPlateTextColor(plaque.P2);
						worksheet.Cell(row, 5).Style.Font.FontColor = GetPlateTextColor(plaque.P2);
						worksheet.Cell(row, 6).Style.Font.FontColor = GetPlateTextColor(plaque.P2);

						row++;
					}
				}
			}
		}

		worksheet.Columns().AdjustToContents();
		worksheet.SheetView.FreezeRows(3);
	}

	private void CreatePlaqueStatisticsSheet(XLWorkbook workbook, List<GetPlaqueMovementResponseDto> data, GetPlaqueMovementRequestDto request)
	{
		var worksheet = workbook.Worksheets.Add("آمار گزارش");
		worksheet.RightToLeft = true;

		worksheet.Cell("A1").Value = "آمار کلی گزارش تردد پلاک‌ها";
		worksheet.Range("A1:D1").Merge();

		worksheet.Cell("A1").Style.Font.Bold = true;
		worksheet.Cell("A1").Style.Font.FontSize = 16;
		worksheet.Cell("A1").Style.Font.FontColor = XLColor.DarkBlue;

		var allDays = data
			.SelectMany(p => p.Gates)
			.SelectMany(g => g.Days)
			.ToList();

		var totalPlaques = data
			.Select(x => x.PlaqueText)
			.Where(x => !string.IsNullOrEmpty(x))
			.Distinct()
			.Count();

		var totalDrivers = data
			.Where(x => !string.IsNullOrEmpty(x.PersonName))
			.Select(x => x.PersonName)
			.Distinct()
			.Count();

		var totalGates = data
			.SelectMany(x => x.Gates)
			.Select(x => x.GateId)
			.Distinct()
			.Count();

		var totalDays = allDays.Count;

		var totalMovements = allDays.Sum(x => x.Movements.Count);

		var totalMinutes = allDays.Sum(x => x.TotalPresenceInMinutes);

		var stats = new[]
		{
			("تعداد پلاک‌های شناسایی‌شده", totalPlaques.ToString()),
			("تعداد رانندگان", totalDrivers.ToString()),
			("تعداد گیت‌ها", totalGates.ToString()),
			("تعداد روزهای ثبت‌شده", totalDays.ToString()),
			("تعداد کل ترددها", totalMovements.ToString()),
			("مجموع مدت حضور (دقیقه)", totalMinutes.ToString()),
			("مجموع مدت حضور (ساعت)", Math.Round(totalMinutes / 60.0, 2).ToString()),
			(
				"میانگین حضور روزانه (دقیقه)",
				totalDays > 0
					? Math.Round(totalMinutes / (double)totalDays, 2).ToString()
					: "0"
			)
		};

		for (int i = 0; i < stats.Length; i++)
		{
			worksheet.Cell(i + 3, 1).Value = stats[i].Item1;
			worksheet.Cell(i + 3, 2).Value = stats[i].Item2;

			worksheet.Cell(i + 3, 1).Style.Font.Bold = true;
			worksheet.Cell(i + 3, 1).Style.Fill.BackgroundColor =
				XLColor.FromArgb(217, 225, 242);
		}

		worksheet.Cell("A13").Value = "اطلاعات فیلتر";
		worksheet.Range("A13:B13").Merge();
		worksheet.Cell("A13").Style.Font.Bold = true;

		worksheet.Cell("A14").Value = "بازه زمانی";
		worksheet.Cell("B14").Value = $"{request.FromDate} تا {request.ToDate}";

		worksheet.Cell("A15").Value = "تاریخ تولید گزارش";
		worksheet.Cell("B15").Value = DateTime.Now.ToString("yyyy/MM/dd HH:mm");

		worksheet.Column(1).Width = 35;
		worksheet.Column(2).Width = 30;

		worksheet.Columns().AdjustToContents();
	}

	// متدهای کمکی
	private string GetPresenceStatus(int totalMinutes)
	{
		return totalMinutes switch
		{
			>= 480 => "حضور کامل",
			>= 240 => "حضور نیمه",
			> 0 => "حضور کوتاه",
			_ => "بدون حضور"
		};
	}

	private XLColor GetStatusColor(int totalMinutes)
	{
		return totalMinutes switch
		{
			>= 480 => XLColor.DarkGreen,
			>= 240 => XLColor.Orange,
			> 0 => XLColor.Red,
			_ => XLColor.Gray
		};
	}

	private string GetMovementStatus(MovementDto movement)
	{
		return movement.ExitTime == null ? "ناتمام" : "کامل";
	}

	private TimeSpan CalculateMovementDuration(MovementDto movement)
	{
		if (movement.ExitTime == null) return TimeSpan.Zero;

		if (DateTime.TryParse(movement.EnterTime, out DateTime enter) &&
			DateTime.TryParse(movement.ExitTime, out DateTime exit))
		{
			return exit - enter;
		}
		return TimeSpan.Zero;
	}

	private XLColor GetPlateBackgroundColor(string letter)
	{
		return letter switch
		{
			"ت" or "ع" or "ک" => XLColor.FromHtml("#fdca14"),
			"پ" or "ث" => XLColor.FromHtml("#005429"),
			"آ" => XLColor.FromHtml("#ed1b24"),
			_ => XLColor.White
		};
	}

	private XLColor GetPlateTextColor(string letter)
	{
		return letter switch
		{
			"پ" or "ث" or "آ" => XLColor.White,
			_ => XLColor.Black
		};
	}

	private string MapPlateLetter(string letter)
	{
		return letter switch
		{
			"ه" => "ھ",
			"ا" => "الف",
			"آ" => "الف",
			_ => letter
		};
	}

	private string FormatDuration(int totalMinutes)
	{
		var hours = totalMinutes / 60;
		var minutes = totalMinutes % 60;

		if (hours == 0)
			return $"{minutes} دقیقه";

		if (minutes == 0)
			return $"{hours} ساعت";

		return $"{hours} ساعت و {minutes} دقیقه";
	}


	public static byte[] GeneratePersonnelMovementReport(GetPersonnelMovementRequestDto request,PaginationResponseDto<GetPersonnelMovementResponseDto> response)
	{
		using (var workbook = new XLWorkbook())
		{
			// تنظیم encoding برای پشتیبانی از فارسی
			Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

			// ایجاد worksheet
			var worksheet = workbook.Worksheets.Add("گزارش تردد پرسنل");

			// استایل‌های全局
			var titleStyle = workbook.Style;
			titleStyle.Font.Bold = true;
			titleStyle.Font.FontSize = 14;
			titleStyle.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
			titleStyle.Alignment.Vertical = XLAlignmentVerticalValues.Center;

			var headerStyle = workbook.Style;
			headerStyle.Font.Bold = true;
			headerStyle.Font.FontSize = 11;
			headerStyle.Fill.BackgroundColor = XLColor.FromArgb(79, 129, 189);
			headerStyle.Font.FontColor = XLColor.White;
			headerStyle.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
			headerStyle.Alignment.Vertical = XLAlignmentVerticalValues.Center;
			headerStyle.Border.OutsideBorder = XLBorderStyleValues.Thin;

			var dataStyle = workbook.Style;
			dataStyle.Font.FontSize = 10;
			dataStyle.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
			dataStyle.Alignment.Vertical = XLAlignmentVerticalValues.Center;
			dataStyle.Border.OutsideBorder = XLBorderStyleValues.Thin;

			// عنوان اصلی
			worksheet.Cell("A1").Value = "گزارش تردد پرسنل";
			worksheet.Range("A1:H1").Merge();
			worksheet.Cell("A1").Style = titleStyle;

			// اطلاعات فیلترها
			worksheet.Cell("A2").Value = $"بازه زمانی: {request.FromDate} تا {request.ToDate}";
			worksheet.Range("A2:H2").Merge();
			worksheet.Cell("A2").Style.Font.Bold = true;
			worksheet.Cell("A2").Style.Font.FontSize = 11;

			// هدرهای جدول
			var headers = new[]
			{
				"ردیف", "کد پرسنل", "نام پرسنل", "نام گیت", "تاریخ", "مدت حضور (دقیقه)",
				"مدت حضور (ساعت)", "ترددها"
			};

			for (int i = 0; i < headers.Length; i++)
			{
				worksheet.Cell(4, i + 1).Value = headers[i];
				worksheet.Cell(4, i + 1).Style = headerStyle;
			}

			int row = 5;
			int counter = 1;

			// پر کردن داده‌ها
			foreach (var person in response.Data)
			{
				foreach (var gate in person.Gates)
				{
					foreach (var day in gate.Days)
					{
						// جمع‌آوری اطلاعات ترددها
						var movementsInfo = new StringBuilder();
						foreach (var movement in day.Movements)
						{
							movementsInfo.AppendLine(
								$"ورود: {movement.EnterTime} - خروج: {movement.ExitTime ?? "---"}");
						}

						worksheet.Cell(row, 1).Value = counter++;
						worksheet.Cell(row, 2).Value = person.PersonId.ToString();
						worksheet.Cell(row, 3).Value = person.PersonName;
						worksheet.Cell(row, 4).Value = gate.GateName;
						worksheet.Cell(row, 5).Value = day.Day;
						worksheet.Cell(row, 6).Value = day.TotalPresenceInMinutes;
						worksheet.Cell(row, 7).Value = Math.Round(day.TotalPresenceInMinutes / 60.0, 2);
						worksheet.Cell(row, 8).Value = movementsInfo.ToString();

						// اعمال استایل به ردیف داده
						for (int col = 1; col <= 8; col++)
						{
							worksheet.Cell(row, col).Style = dataStyle;

							// رنگ‌آمیزی متناوب ردیف‌ها
							if (row % 2 == 0)
							{
								worksheet.Cell(row, col).Style.Fill.BackgroundColor = XLColor.FromArgb(242, 242, 242);
								worksheet.Cell(row, col).Style.Font.FontColor = XLColor.FromArgb(0, 0, 0);
							}
						}

						row++;
					}
				}
			}

			// تنظیم عرض ستون‌ها
			worksheet.Column(1).Width = 8;  // ردیف
			worksheet.Column(2).Width = 36; // کد پرسنل
			worksheet.Column(3).Width = 25; // نام پرسنل
			worksheet.Column(4).Width = 20; // نام گیت
			worksheet.Column(5).Width = 15; // تاریخ
			worksheet.Column(6).Width = 18; // مدت حضور دقیقه
			worksheet.Column(7).Width = 18; // مدت حضور ساعت
			worksheet.Column(8).Width = 40; // ترددها

			// اعمال border به کل جدول
			var dataRange = worksheet.Range(4, 1, row - 1, 8);
			dataRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
			dataRange.Style.Border.OutsideBorder = XLBorderStyleValues.Medium;

			// فریز کردن هدرها
			//worksheet.SheetView.FreezeRows(4);

			// اضافه کردن آمار کلی
			worksheet.Cell(row + 2, 1).Value = "آمار کلی:";
			worksheet.Cell(row + 2, 1).Style.Font.Bold = true;
			worksheet.Cell(row + 2, 1).Style.Font.FontSize = 12;

			worksheet.Cell(row + 3, 1).Value = "تعداد کل پرسنل:";
			worksheet.Cell(row + 3, 2).Value = response.Data.Count;

			worksheet.Cell(row + 4, 1).Value = "تعداد کل رکوردها:";
			worksheet.Cell(row + 4, 2).Value = counter - 1;

			var totalMinutes = response.Data.Sum(p =>
				p.Gates.Sum(g => g.Days.Sum(d => d.TotalPresenceInMinutes)));
			worksheet.Cell(row + 5, 1).Value = "مجموع مدت حضور (ساعت):";
			worksheet.Cell(row + 5, 2).Value = Math.Round(totalMinutes / 60.0, 2);

			// تاریخ تولید گزارش
			worksheet.Cell(row + 7, 1).Value = "تاریخ تولید گزارش:";
			worksheet.Cell(row + 7, 2).Value = DateTime.Now.ToPersian();
			worksheet.Cell(row + 7, 2).Style.Font.Bold = true;

			worksheet.Columns().AdjustToContents();

			using (var stream = new MemoryStream())
			{
				workbook.SaveAs(stream);
				var fileBytes = stream.ToArray();

				return fileBytes;
			}
		}
	}
}

public class PivotDataRow
{
	public string PersonName { get; set; }
	public string GateName { get; set; }
	public string Date { get; set; }
	public int TotalMinutes { get; set; }
	public double TotalHours { get; set; }
	public int MovementCount { get; set; }
}
