namespace Didyar.Tozin.WindowsApp.Services;

public class PlateRecognitionSettings
{
	public bool Enabled { get; set; } = true;
	public string Url { get; set; } = "http://localhost:8000/plate";
	public int IntervalSeconds { get; set; } = 2;
	public int TimeoutSeconds { get; set; } = 15;
	public double MinConfidence { get; set; } = 0.5;
}