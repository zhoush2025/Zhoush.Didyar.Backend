using Didyar.Application.Constants;
using Didyar.Application.ExtensionMethods;
using Didyar.Application.Services.Interfaces;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.Extensions.Options;
using SixLabors.Fonts;
using Stimulsoft.Base;
using Stimulsoft.Report;
using Stimulsoft.Report.Components;
using Stimulsoft.Report.Export;
using System.ComponentModel;

namespace Didyar.Application.Services.Implementations;

public class ReportService : IReportService
{
	public Stream ToPdf(string templateFile, Dictionary<string, object> parameters, Dictionary<string, object> businessObjects)
	{
		StiReport report = new StiReport();
		MemoryStream memoryStream = new MemoryStream();
		try
		{
			report.Load(templateFile);
			report.SetParameters(parameters);


			var fontDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Files/Fonts");
			StiFontCollection.AddFontFile(Path.Combine(fontDir, "Vazir.ttf"));
			StiFontCollection.AddFontFile(Path.Combine(fontDir, "Shabnam.ttf"));
			StiFontCollection.AddFontFile(Path.Combine(fontDir, "BNazanin.ttf"));

			foreach (var obj in businessObjects)
			{
				report.RegBusinessObject(obj.Key, obj.Value);
			}


			var pdfSettings = new StiPdfExportSettings()
			{
				EmbeddedFonts = true,
				UseUnicode = true,
				StandardPdfFonts = false,
				ImageQuality = 1f,
				ExportRtfTextAsImage = false,
			};

			report.Render(false);
			report.ExportDocument(StiExportFormat.Pdf, memoryStream, pdfSettings);

			return new MemoryStream(memoryStream.GetBuffer(), 0, (int)memoryStream.Length);
		}
		catch (Exception e)
		{
			throw new AppException(e.ToString());
		}
	}


	public Stream ToExcel(string templateFile, Dictionary<string, object> parameters, Dictionary<string, object> businessObjects)
	{
		StiReport report = new StiReport();
		MemoryStream memoryStream = new MemoryStream();
		StiOptions.Export.Excel.ColumnsRightToLeft = true;

		try
		{
			report.Load(templateFile);
			report.SetParameters(parameters);
			foreach (var obj in businessObjects)
			{
				report.RegBusinessObject(obj.Key, obj.Value);
			}
			//StiExcelExportSettings settings = new StiExcelExportSettings();

			//var settings = new StiExcelExportSettings();
			//settings.ExportEachPageToSheet = true;

			report.Render(false);
			report.ExportDocument(StiExportFormat.Excel, memoryStream);
			return new MemoryStream(memoryStream.GetBuffer(), 0, (int)memoryStream.Length);

		}
		catch (Exception e)
		{

			throw new AppException(e.ToString());
		}
	}

	public Stream ToWord(string templateFile, Dictionary<string, object> parameters, Dictionary<string, object> businessObjects)
	{
		StiReport report = new StiReport();
		MemoryStream memoryStream = new MemoryStream();
		try
		{

			report.Load(templateFile);
			report.SetParameters(parameters);




			foreach (var obj in businessObjects)
			{
				report.RegBusinessObject(obj.Key, obj.Value);
			}
			//StiExcelExportSettings settings = new StiExcelExportSettings();
			report.Render(false);
			report.ExportDocument(StiExportFormat.Word2007, memoryStream);

			return new MemoryStream(memoryStream.GetBuffer(), 0, (int)memoryStream.Length);

		}
		catch (Exception e)
		{

			throw new AppException(e.ToString());
		}
	}

	#region Advanced

	/// <summary>
	/// نام data business object باید حتما Data باشد
	/// نام هدر data business object باید حتما Header باشد
	/// نام فوتر data business object در صورت وجود باید حتما Footer باشد
	/// نام تکست فیلد های data business object باید حتما با DataBody_ شروع شوند
	/// نام تکست فیلد های هدر data business object باید حتما با HeaderBody_ شروع شوند
	/// نام تکست فیلد های فوتر data business object در صورت وجود باید حتما با FooterBody_ شروع شوند
	/// یک ستون با نام RowNumber در فایل استیمول اضافه شود
	/// </summary>
	/// <param name="templateFile"></param>
	/// <param name="parameters"></param>
	/// <param name="businessObjects"></param>
	/// <param name="allColumns">لیست نام تمام ستون های گزارش</param>
	/// <param name="selectedColumns">لیست نام ستون های انتخابی برای نمایش</param>
	/// <returns></returns>
	/// <exception cref="ArgumentNullException"></exception>
	/// <exception cref="AppException"></exception>
	public Stream ToAdvancedPdf(string templateFile, Dictionary<string, object> parameters, Dictionary<string, object> businessObjects, List<string> allColumns, List<string> selectedColumns)
	{
		StiReport report = new StiReport();
		MemoryStream memoryStream = new MemoryStream();

		if (selectedColumns is null || selectedColumns.Count == 0)
			throw new ArgumentNullException("selectedColumns", "ستون های انتخابی نباید خالی باشند");

		try
		{
			report.Load(templateFile);
			report.SetParameters(parameters);

			var fontDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Files/Fonts");
			StiFontCollection.AddFontFile(Path.Combine(fontDir, "Vazir.ttf"));
			StiFontCollection.AddFontFile(Path.Combine(fontDir, "Shabnam.ttf"));

			#region Table Config:

			var rowNumberText = "RowNumber";
			if (!allColumns.Contains(rowNumberText))
				allColumns.Insert(0, rowNumberText);

			if (!selectedColumns.Contains(rowNumberText))
				selectedColumns.Insert(0, rowNumberText);

			// Ensure that the components in "Header" and "Data" follow the order of selectedColumns
			var headerBand = report.GetComponentByName("Header") as StiHeaderBand;
			var dataBand = report.GetComponentByName("Data") as StiDataBand;
			var footerBand = report.GetComponentByName("Footer") as StiFooterBand;

			var headerComponents = new List<StiComponent>();
			var dataComponents = new List<StiComponent>();
			var footerComponents = new List<StiComponent>();

			// Reorder Header and Data components based on the selectedColumns order
			foreach (var column in selectedColumns)
			{
				var headerComponent = report.GetComponentByName("HeaderBody_" + column) as StiText;
				var dataComponent = report.GetComponentByName("DataBody_" + column) as StiText;
				var footerComponent = report.GetComponentByName("FooterBody_" + column) as StiText;

				if (headerComponent != null)
					headerComponents.Add(headerComponent);
				if (dataComponent != null)
					dataComponents.Add(dataComponent);
				if (footerComponent != null)
					footerComponents.Add(footerComponent);
			}

			// Now we reset the components in the proper order
			headerBand?.Components.Clear();
			dataBand?.Components.Clear();
			footerBand?.Components.Clear();

			foreach (var headerComponent in headerComponents)
			{
				headerBand?.Components.Add(headerComponent);
			}

			foreach (var dataComponent in dataComponents)
			{
				dataBand?.Components.Add(dataComponent);
			}

			foreach (var footerComponent in footerComponents)
			{
				footerBand?.Components.Add(footerComponent);
			}

			// Adjust widths and positions based on enabled components
			double width = dataBand?.Width ?? 0;
			double columnCount = selectedColumns.Count;
			double singleWidth = width / columnCount;
			double left = width;
			double headerLeft = width;
			double footerLeft = width;

			foreach (var comp in dataComponents)
			{
				if (comp.Enabled)
				{
					left -= singleWidth;
					comp.Width = singleWidth;
					comp.Left = left;
				}
			}

			foreach (var comp in headerComponents)
			{
				if (comp.Enabled)
				{
					headerLeft -= singleWidth;
					comp.Width = singleWidth;
					comp.Left = headerLeft;
				}
			}

			foreach (var comp in footerComponents)
			{
				if (comp.Enabled)
				{
					footerLeft -= singleWidth;
					comp.Width = singleWidth;
					comp.Left = footerLeft;
				}
			}

			#endregion

			foreach (var obj in businessObjects)
			{
				report.RegBusinessObject(obj.Key, obj.Value);
			}
			//StiExcelExportSettings settings = new StiExcelExportSettings();


			var pdfSettings = new StiPdfExportSettings()
			{
				EmbeddedFonts = true,
				UseUnicode = true,
				StandardPdfFonts = false,
				ImageQuality = 1f,
				ExportRtfTextAsImage = false,
			};

			report.Render(false);
			report.ExportDocument(StiExportFormat.Pdf, memoryStream, pdfSettings);

			return new MemoryStream(memoryStream.GetBuffer(), 0, (int)memoryStream.Length);

		}
		catch (Exception e)
		{

			throw new AppException(e.ToString());
		}
	}

	/// <summary>
	/// نام data business object باید حتما Data باشد
	/// نام هدر data business object باید حتما Header باشد
	/// نام فوتر data business object در صورت وجود باید حتما Footer باشد
	/// نام تکست فیلد های data business object باید حتما با DataBody_ شروع شوند
	/// نام تکست فیلد های هدر data business object باید حتما با HeaderBody_ شروع شوند
	/// نام تکست فیلد های فوتر data business object در صورت وجود باید حتما با FooterBody_ شروع شوند
	/// یک ستون با نام RowNumber در فایل استیمول اضافه شود
	/// </summary>
	/// <param name="templateFile"></param>
	/// <param name="parameters"></param>
	/// <param name="businessObjects"></param>
	/// <param name="allColumns">لیست نام تمام ستون های گزارش</param>
	/// <param name="selectedColumns">لیست نام ستون های انتخابی برای نمایش</param>
	/// <returns></returns>
	/// <exception cref="ArgumentNullException"></exception>
	/// <exception cref="AppException"></exception>
	public Stream ToAdvancedExcel(string templateFile, Dictionary<string, object> parameters, Dictionary<string, object> businessObjects, List<string> allColumns, List<string> selectedColumns)
	{
		StiReport report = new StiReport();
		MemoryStream memoryStream = new MemoryStream();

		if (selectedColumns is null || selectedColumns.Count == 0)
			throw new ArgumentNullException("selectedColumns", "ستون های انتخابی نباید خالی باشند");

		try
		{
			report.Load(templateFile);
			report.SetParameters(parameters);

			StiFontCollection.AddFontFile("wwwroot/Files/Fonts/Shabnam.ttf");

			#region Table Config:

			var rowNumberText = "RowNumber";
			if (!allColumns.Contains(rowNumberText))
				allColumns.Insert(0, rowNumberText);

			if (!selectedColumns.Contains(rowNumberText))
				selectedColumns.Insert(0, rowNumberText);

			// Ensure that the components in "Header" and "Data" follow the order of selectedColumns
			var headerBand = report.GetComponentByName("Header") as StiHeaderBand;
			var dataBand = report.GetComponentByName("Data") as StiDataBand;
			var footerBand = report.GetComponentByName("Footer") as StiFooterBand;

			var headerComponents = new List<StiComponent>();
			var dataComponents = new List<StiComponent>();
			var footerComponents = new List<StiComponent>();

			// Reorder Header and Data components based on the selectedColumns order
			foreach (var column in selectedColumns)
			{
				var headerComponent = report.GetComponentByName("HeaderBody_" + column) as StiText;
				var dataComponent = report.GetComponentByName("DataBody_" + column) as StiText;
				var footerComponent = report.GetComponentByName("FooterBody_" + column) as StiText;

				if (headerComponent != null)
					headerComponents.Add(headerComponent);
				if (dataComponent != null)
					dataComponents.Add(dataComponent);
				if (footerComponent != null)
					footerComponents.Add(footerComponent);
			}

			// Now we reset the components in the proper order
			headerBand?.Components.Clear();
			dataBand?.Components.Clear();
			footerBand?.Components.Clear();

			foreach (var headerComponent in headerComponents)
			{
				headerBand?.Components.Add(headerComponent);
			}

			foreach (var dataComponent in dataComponents)
			{
				dataBand?.Components.Add(dataComponent);
			}

			foreach (var footerComponent in footerComponents)
			{
				footerBand?.Components.Add(footerComponent);
			}

			// Adjust widths and positions based on enabled components
			double width = dataBand?.Width ?? 0;
			double columnCount = selectedColumns.Count;
			double singleWidth = width / columnCount;
			double left = width;
			double headerLeft = width;
			double footerLeft = width;

			foreach (var comp in dataComponents)
			{
				if (comp.Enabled)
				{
					left -= singleWidth;
					comp.Width = singleWidth;
					comp.Left = left;
				}
			}

			foreach (var comp in headerComponents)
			{
				if (comp.Enabled)
				{
					headerLeft -= singleWidth;
					comp.Width = singleWidth;
					comp.Left = headerLeft;
				}
			}

			foreach (var comp in footerComponents)
			{
				if (comp.Enabled)
				{
					footerLeft -= singleWidth;
					comp.Width = singleWidth;
					comp.Left = footerLeft;
				}
			}

			#endregion

			foreach (var obj in businessObjects)
			{
				report.RegBusinessObject(obj.Key, obj.Value);
			}
			//StiExcelExportSettings settings = new StiExcelExportSettings();
			report.Render(false);
			report.ExportDocument(StiExportFormat.Excel, memoryStream);

			return new MemoryStream(memoryStream.GetBuffer(), 0, (int)memoryStream.Length);

		}
		catch (Exception e)
		{

			throw new AppException(e.ToString());
		}
	}

	/// <summary>
	/// نام data business object باید حتما Data باشد
	/// نام هدر data business object باید حتما Header باشد
	/// نام فوتر data business object در صورت وجود باید حتما Footer باشد
	/// نام تکست فیلد های data business object باید حتما با DataBody_ شروع شوند
	/// نام تکست فیلد های هدر data business object باید حتما با HeaderBody_ شروع شوند
	/// نام تکست فیلد های فوتر data business object در صورت وجود باید حتما با FooterBody_ شروع شوند
	/// یک ستون با نام RowNumber در فایل استیمول اضافه شود
	/// </summary>
	/// <param name="templateFile"></param>
	/// <param name="parameters"></param>
	/// <param name="businessObjects"></param>
	/// <param name="allColumns">لیست نام تمام ستون های گزارش</param>
	/// <param name="selectedColumns">لیست نام ستون های انتخابی برای نمایش</param>
	/// <returns></returns>
	/// <exception cref="ArgumentNullException"></exception>
	/// <exception cref="AppException"></exception>
	public Stream ToAdvancedWord(string templateFile, Dictionary<string, object> parameters, Dictionary<string, object> businessObjects, List<string> allColumns, List<string> selectedColumns)
	{
		StiReport report = new StiReport();
		MemoryStream memoryStream = new MemoryStream();

		if (selectedColumns is null || selectedColumns.Count == 0)
			throw new ArgumentNullException("selectedColumns", "ستون های انتخابی نباید خالی باشند");

		try
		{
			report.Load(templateFile);
			report.SetParameters(parameters);

			StiFontCollection.AddFontFile("wwwroot/Files/Fonts/Shabnam.ttf");

			#region Table Config:

			var rowNumberText = "RowNumber";
			if (!allColumns.Contains(rowNumberText))
				allColumns.Insert(0, rowNumberText);

			if (!selectedColumns.Contains(rowNumberText))
				selectedColumns.Insert(0, rowNumberText);

			// Ensure that the components in "Header" and "Data" follow the order of selectedColumns
			var headerBand = report.GetComponentByName("Header") as StiHeaderBand;
			var dataBand = report.GetComponentByName("Data") as StiDataBand;
			var footerBand = report.GetComponentByName("Footer") as StiFooterBand;

			var headerComponents = new List<StiComponent>();
			var dataComponents = new List<StiComponent>();
			var footerComponents = new List<StiComponent>();

			// Reorder Header and Data components based on the selectedColumns order
			foreach (var column in selectedColumns)
			{
				var headerComponent = report.GetComponentByName("HeaderBody_" + column) as StiText;
				var dataComponent = report.GetComponentByName("DataBody_" + column) as StiText;
				var footerComponent = report.GetComponentByName("FooterBody_" + column) as StiText;

				if (headerComponent != null)
					headerComponents.Add(headerComponent);
				if (dataComponent != null)
					dataComponents.Add(dataComponent);
				if (footerComponent != null)
					footerComponents.Add(footerComponent);
			}

			// Now we reset the components in the proper order
			headerBand?.Components.Clear();
			dataBand?.Components.Clear();
			footerBand?.Components.Clear();

			foreach (var headerComponent in headerComponents)
			{
				headerBand?.Components.Add(headerComponent);
			}

			foreach (var dataComponent in dataComponents)
			{
				dataBand?.Components.Add(dataComponent);
			}

			foreach (var footerComponent in footerComponents)
			{
				footerBand?.Components.Add(footerComponent);
			}

			// Adjust widths and positions based on enabled components
			double width = dataBand?.Width ?? 0;
			double columnCount = selectedColumns.Count;
			double singleWidth = width / columnCount;
			double left = width;
			double headerLeft = width;
			double footerLeft = width;

			foreach (var comp in dataComponents)
			{
				if (comp.Enabled)
				{
					left -= singleWidth;
					comp.Width = singleWidth;
					comp.Left = left;
				}
			}

			foreach (var comp in headerComponents)
			{
				if (comp.Enabled)
				{
					headerLeft -= singleWidth;
					comp.Width = singleWidth;
					comp.Left = headerLeft;
				}
			}

			foreach (var comp in footerComponents)
			{
				if (comp.Enabled)
				{
					footerLeft -= singleWidth;
					comp.Width = singleWidth;
					comp.Left = footerLeft;
				}
			}

			#endregion

			foreach (var obj in businessObjects)
			{
				report.RegBusinessObject(obj.Key, obj.Value);
			}
			//StiExcelExportSettings settings = new StiExcelExportSettings();
			report.Render(false);
			report.ExportDocument(StiExportFormat.Word2007, memoryStream);

			return new MemoryStream(memoryStream.GetBuffer(), 0, (int)memoryStream.Length);

		}
		catch (Exception e)
		{

			throw new AppException(e.ToString());
		}
	}


	//public void CreateExcelFile(ExcelFileRequest request)
	//{
	//    ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

	//    using var package = new ExcelPackage();

	//    foreach (var sheetData in request.Sheets)
	//    {
	//        var sheet = package.Workbook.Worksheets.Add(sheetData.SheetName);
	//        sheet.View.RightToLeft = true;

	//        int startRow = 1;

	//        if (sheetData.Filters != null && sheetData.Filters.Any())
	//        {
	//            foreach (var filter in sheetData.Filters)
	//            {
	//                sheet.Cells[startRow, 1].Value = $"{filter.Key} {filter.Value}";
	//                sheet.Cells[startRow, 1, startRow, sheetData.Headers.Count].Merge = true;
	//                sheet.Cells[startRow, 1].Style.Font.Bold = true;
	//                sheet.Cells[startRow, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
	//                startRow++;
	//            }
	//        }

	//        for (int col = 0; col < sheetData.Headers.Count; col++)
	//        {
	//            var cell = sheet.Cells[startRow, col + 1];
	//            cell.Value = sheetData.Headers[col];
	//            cell.Style.Font.Bold = true;
	//            cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
	//            cell.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
	//            cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
	//        }

	//        startRow++; 

	//        for (int row = 0; row < sheetData.Rows.Count; row++)
	//        {
	//            for (int col = 0; col < sheetData.Rows[row].Count; col++)
	//            {
	//                var cell = sheet.Cells[startRow + row, col + 1];
	//                cell.Value = sheetData.Rows[row][col];
	//                cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
	//            }
	//        }

	//        int dataStartRow = startRow;
	//        int dataEndRow = startRow + sheetData.Rows.Count - 1;

	//        int summaryRow = dataEndRow + 1;

	//        void FormatSummaryRow(int rowIndex, string title, string formulaFunc)
	//        {
	//            sheet.Cells[rowIndex, 1].Value = title;
	//            sheet.Cells[rowIndex, 1].Style.Font.Bold = true;

	//            for (int col = 2; col <= sheetData.Headers.Count; col++)
	//            {
	//                if (col == 2)
	//                {
	//                    sheet.Cells[rowIndex, col].Value = "";
	//                    continue;
	//                }

	//                var cell = sheet.Cells[rowIndex, col];
	//                cell.Formula = $"{formulaFunc}({sheet.Cells[dataStartRow, col].Address}:{sheet.Cells[dataEndRow, col].Address})";

	//                cell.Style.Numberformat.Format = "0.00";
	//            }

	//            using (var range = sheet.Cells[rowIndex, 1, rowIndex, sheetData.Headers.Count])
	//            {
	//                range.Style.Fill.PatternType = ExcelFillStyle.Solid;
	//                range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
	//            }
	//        }


	//        FormatSummaryRow(summaryRow, "حداقل", "MIN");
	//        FormatSummaryRow(++summaryRow, "حداکثر", "MAX");
	//        FormatSummaryRow(++summaryRow, "میانگین", "AVERAGE");

	//        sheet.Cells[sheet.Dimension.Address].AutoFitColumns();

	//        using (var range = sheet.Cells[1, 1, summaryRow, sheetData.Headers.Count])
	//        {
	//            range.Style.Border.Top.Style = ExcelBorderStyle.Thin;
	//            range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
	//            range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
	//            range.Style.Border.Right.Style = ExcelBorderStyle.Thin;
	//        }
	//    }

	//    var fileInfo = new FileInfo(request.FilePath);
	//    package.Workbook.Calculate();
	//    package.SaveAs(fileInfo);
	//}

	#endregion
}
