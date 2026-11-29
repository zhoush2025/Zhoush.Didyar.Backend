using Stimulsoft.Report.Dictionary;
using Stimulsoft.Report.Export;
using Stimulsoft.Report;

namespace Didyar.Application.ExtensionMethods;

public static class StimulsoftExtensions
{
	public static void SetParameters(this StiReport report, Dictionary<string, object> parameters)
	{
		foreach (var item in parameters)
		{
			report.Dictionary.Variables[item.Key] = new StiVariable(item.Key, item.Value);
		}
	}

	public static void ExportToPdf(this StiReport report, string exportFilePath)
	{
		//Stimulsoft.Base.StiFontCollection.AddFontFile("wwwroot/Fonts/CustomFN.ttf");

		StiPdfExportSettings settings = new StiPdfExportSettings();
		//settings.UseDigitalSignature = true;
		//settings.GetCertificateFromCryptoUI = false;
		//settings.UseLocalMachineCertificates = true;
		settings.AllowEditable = StiPdfAllowEditable.No;

		//settings.ExportRtfTextAsImage = true;

		//using (MemoryStream memstr = new MemoryStream())
		//{
		//    report.ExportDocument(StiExportFormat.ImagePng, memstr, settings); // Error occurred here!
		//}
		report.ExportDocument(StiExportFormat.Pdf, exportFilePath, settings);
	}
}
