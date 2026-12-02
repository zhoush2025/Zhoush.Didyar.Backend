using Didyar.Tozin.WindowsApp.Models.Weighings;
using FastReport;
using global::Didyar.Tozin.WindowsApp.Data;
using global::Didyar.Tozin.WindowsApp.Services.Interfaces;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using FastReport.Export.Image;
using Didyar.Tozin.WindowsApp.Models.Printing;
using PrintSettings = Didyar.Tozin.WindowsApp.Models.Printing.PrintSettings;

namespace Didyar.Tozin.WindowsApp.Services.Implementations;

public sealed class PrintService : IPrintService
{
	// مسیر: %LocalAppData%\DidyarTozin\Reports\Weighing.frx  (با آپدیت برنامه از بین نمی‌رود)
	private static readonly string UserTemplate = Path.Combine(
		Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
		"DidyarTozin", "Reports", "Weighing.frx");

	private static readonly string DesignerFolder = Path.Combine(AppContext.BaseDirectory, "Tools", "Designer");

	private const string FontName = "Vazirmatn FD";
	private const float Cm = 37.8f; // واحد FastReport پیکسل است (۱ سانتی‌متر ≈ ۳۷٫۸)

	private readonly IPrintSettingsStore _settings;

	public PrintService(IPrintSettingsStore settings) => _settings = settings;

	public string TemplatePath
	{
		get
		{
			if (!File.Exists(UserTemplate))
				CreateDefaultTemplate();
			return UserTemplate;
		}
	}

	public string[] GetPrinters() =>
		PrinterSettings.InstalledPrinters.Cast<string>().OrderBy(x => x).ToArray();

	// ───────────────────────── چاپ و پیش‌نمایش ─────────────────────────

	public Task PrintAsync(Weighing weighing) => Task.Run(() =>
	{
		var s = _settings.Load();
		var folder = Path.Combine(Path.GetTempPath(), $"tozin-print-{Guid.NewGuid():N}");
		Directory.CreateDirectory(folder);

		try
		{
			float paperWidthMm = 148, paperHeightMm = 210;   // پیش‌فرض A5 اگر از قالب خوانده نشد

			using (var report = Prepare(weighing))
			{
				// اندازه‌ی کاغذ دقیقاً همان که در Designer روی صفحه تنظیم شده
				if (report.Pages.Count > 0 && report.Pages[0] is ReportPage page)
				{
					paperWidthMm = page.PaperWidth;
					paperHeightMm = page.PaperHeight;
				}

				using var export = new ImageExport
				{
					ImageFormat = ImageExportFormat.Png,
					SeparateFiles = true,
					ResolutionX = 300,
					ResolutionY = 300
				};
				report.Export(export, Path.Combine(folder, "page.png"));
			}

			var files = Directory.GetFiles(folder, "*.png")
				.OrderBy(f => f, StringComparer.OrdinalIgnoreCase).ToList();

			if (files.Count == 0)
				throw new InvalidOperationException("گزارش صفحه‌ای تولید نکرد.");

			PrintImages(files, s, paperWidthMm, paperHeightMm);
		}
		finally
		{
			try { Directory.Delete(folder, recursive: true); } catch { /* ignore */ }
		}
	});

	private static void PrintImages(IReadOnlyList<string> files, PrintSettings s, float paperWidthMm, float paperHeightMm)
	{
		// میلی‌متر ← صدم اینچ (واحد چاپ ویندوز)
		var paperW = (int)Math.Round(paperWidthMm / 25.4f * 100f);
		var paperH = (int)Math.Round(paperHeightMm / 25.4f * 100f);

		var images = files.Select(f =>
		{
			using var fs = File.OpenRead(f);
			return new Bitmap(fs);   // در حافظه؛ فایل قفل نمی‌ماند
		}).ToList();

		try
		{
			using var doc = new PrintDocument();

			if (!string.IsNullOrWhiteSpace(s.PrinterName))
				doc.PrinterSettings.PrinterName = s.PrinterName;

			if (!doc.PrinterSettings.IsValid)
				throw new InvalidOperationException(
					$"چاپگر «{doc.PrinterSettings.PrinterName}» در دسترس نیست. در تنظیمات چاپ، چاپگر را دوباره انتخاب کنید.");

			doc.DocumentName = "Didyar Tozin";
			doc.PrinterSettings.Copies = (short)Math.Clamp(s.Copies, 1, 99);
			doc.PrinterSettings.Collate = true;

			doc.DefaultPageSettings.PaperSize = new PaperSize("DidyarTozin", paperW, paperH);
			doc.DefaultPageSettings.Landscape = false;   // جهت قبلاً در PaperWidth/Height قالب لحاظ شده
			doc.DefaultPageSettings.Margins = new Margins(0, 0, 0, 0);
			doc.OriginAtMargins = false;

			var index = 0;

			doc.PrintPage += (_, e) =>
			{
				var g = e.Graphics!;

				// مبدأ چاپ، لبه‌ی ناحیه‌ی قابل چاپ است؛ به گوشه‌ی کاغذ برمی‌گردانیم
				g.TranslateTransform(-e.PageSettings.HardMarginX, -e.PageSettings.HardMarginY);
				g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;

				// بدون هیچ مقیاسی: عرض و ارتفاع دقیقاً اندازه‌ی کاغذ قالب
				g.DrawImage(images[index], new RectangleF(0, 0, paperW, paperH));

				index++;
				e.HasMorePages = index < images.Count;
			};

			doc.Print();
		}
		finally
		{
			foreach (var img in images)
				img.Dispose();
		}
	}

	public Task PreviewAsync(Weighing weighing) => Task.Run(() =>
	{
		using var report = Prepare(weighing);

		var pdf = Path.Combine(Path.GetTempPath(), $"tozin-preview-{Guid.NewGuid():N}.pdf");
		using (var export = new FastReport.Export.PdfSimple.PDFSimpleExport())
			report.Export(export, pdf);

		Process.Start(new ProcessStartInfo(pdf) { UseShellExecute = true });
	});

	private Report Prepare(Weighing weighing)
	{
		var report = new Report();
		report.Load(TemplatePath);

		RegisterData(report, ReportDataBuilder.Build(weighing));

		report.Prepare();
		return report;
	}

	private static void RegisterData(Report report, System.Data.DataSet data)
	{
		report.RegisterData(data);
		foreach (System.Data.DataTable t in data.Tables)
			report.GetDataSource(t.TableName).Enabled = true;
	}

	// ───────────────────────── Designer ─────────────────────────

	public void EditTemplate()
	{
		var exe = FindDesigner()
			?? throw new FileNotFoundException(
				"ویرایشگر قالب پیدا نشد. فایل‌های FastReport Designer باید در پوشه‌ی Tools\\Designer کنار برنامه باشند.",
				DesignerFolder);

		// ساختار فیلدها داخل فایل نوشته می‌شود تا Designer آن‌ها را در Data Dictionary نشان دهد
		EmbedSchema(TemplatePath);

		Process.Start(new ProcessStartInfo(exe, $"\"{TemplatePath}\"")
		{
			UseShellExecute = true,
			WorkingDirectory = Path.GetDirectoryName(exe)!
		});
	}

	private static string? FindDesigner()
	{
		if (!Directory.Exists(DesignerFolder))
			return null;

		var exes = Directory.GetFiles(DesignerFolder, "*.exe", SearchOption.AllDirectories);

		return exes.FirstOrDefault(f => Path.GetFileName(f).Contains("Designer", StringComparison.OrdinalIgnoreCase))
			?? exes.FirstOrDefault();
	}

	private static void EmbedSchema(string frxPath)
	{
		using var report = new Report();
		report.Load(frxPath);
		RegisterData(report, ReportDataBuilder.Build(ReportDataBuilder.CreateSample()));
		report.Save(frxPath);
	}

	// ───────────────────────── قالب پیش‌فرض ─────────────────────────

	public void ResetTemplate() => CreateDefaultTemplate();

	/// <summary>یک رسید ساده‌ی A5 راست‌به‌چپ؛ کاربر می‌تواند بعداً در Designer تغییرش بدهد.</summary>
	private static void CreateDefaultTemplate()
	{
		Directory.CreateDirectory(Path.GetDirectoryName(UserTemplate)!);

		using var report = new Report();
		RegisterData(report, ReportDataBuilder.Build(ReportDataBuilder.CreateSample()));

		var page = new ReportPage
		{
			Name = "Page1",
			PaperWidth = 148,   // mm  (A5)
			PaperHeight = 210,
			LeftMargin = 8,
			RightMargin = 8,
			TopMargin = 8,
			BottomMargin = 8
		};
		report.Pages.Add(page);

		// ───── سربرگ ─────
		var title = new ReportTitleBand { Name = "Title", Height = 8.2f * Cm };
		page.ReportTitle = title;

		var width = (148 - 16) / 10f * Cm;   // عرض قابل چاپ

		title.Objects.Add(Text("TTitle", "رسید توزین", 0, 0, width, 1.0f * Cm, 16, bold: true, center: true));
		title.Objects.Add(Text("TStatus", "[Weighing.StatusText]", 0, 1.0f * Cm, width, 0.6f * Cm, 9, center: true));

		var y = 1.9f * Cm;
		var half = width / 2;
		var lines = new (string Label, string Field)[]
		{
			("پلاک", "PlateDisplay"), ("شماره قبض", "ReceiptNumber"),
			("راننده", "DriverName"), ("شرکت", "CompanyName"),
			("نوع وسیله", "VehicleType"), ("سریال", "Serial"),
			("مبلغ", "AmountText"), ("پرداخت", "PaymentText"),
			("اپراتور", "OperatorName"), ("تاریخ", "CompletedDateTime"),
		};

		for (var i = 0; i < lines.Length; i++)
		{
			var col = i % 2;                     // ۰ = راست ، ۱ = چپ
			var row = i / 2;
			var x = col == 0 ? half : 0;
			title.Objects.Add(Text($"L{i}", $"{lines[i].Label}:  [Weighing.{lines[i].Field}]",
				x, y + row * 0.75f * Cm, half, 0.7f * Cm, 10));
		}

		var sumY = y + 5 * 0.75f * Cm + 0.2f * Cm;
		title.Objects.Add(Text("TTotal", "جمع وزن بار:  [Weighing.TotalNetText] کیلوگرم",
			0, sumY, width, 0.8f * Cm, 12, bold: true, center: true));

		// ───── جدول وزن‌گیری‌ها ─────
		var header = new PageHeaderBand { Name = "Header", Height = 0.8f * Cm };
		page.PageHeader = header;
		AddRowCells(header, width, new[] { "#", "نوع", "وزن (kg)", "اختلاف", "نوع بار" }, bold: true);

		var data = new DataBand
		{
			Name = "Data1",
			Height = 0.8f * Cm,
			DataSource = report.GetDataSource("Passes")
		};
		page.Bands.Add(data);
		AddRowCells(data, width, new[]
		{
			"[Passes.Sequence]", "[Passes.Kind]", "[Passes.Weight]", "[Passes.Delta]", "[Passes.Cargo]"
		}, bold: false);

		report.Save(UserTemplate);
	}

	private static void AddRowCells(BandBase band, float width, string[] cells, bool bold)
	{
		// نسبت عرض ستون‌ها از راست به چپ
		var ratios = new[] { 0.08f, 0.14f, 0.28f, 0.22f, 0.28f };
		var x = width;

		for (var i = 0; i < cells.Length; i++)
		{
			var w = width * ratios[i];
			x -= w;
			var t = Text($"{band.Name}_{i}", cells[i], x, 0, w, 0.8f * Cm, 10, bold: bold, center: true);
			t.Border.Lines = BorderLines.All;
			band.Objects.Add(t);
		}
	}

	private static TextObject Text(string name, string text, float x, float y, float w, float h,
		float size, bool bold = false, bool center = false) => new()
		{
			Name = name,
			Text = text,
			Bounds = new RectangleF(x, y, w, h),
			Font = new Font(FontName, size, bold ? FontStyle.Bold : FontStyle.Regular),
			RightToLeft = true,
			HorzAlign = center ? HorzAlign.Center : HorzAlign.Right,
			VertAlign = VertAlign.Center
		};
}
