namespace Didyar.Tozin.WindowsApp.Models.Printing;

public sealed class PrintSettings
{
	public string? PrinterName { get; set; }
	public int Copies { get; set; } = 1;
}