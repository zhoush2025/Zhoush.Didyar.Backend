using System.Text.Json.Serialization;

namespace Didyar.Tozin.WindowsApp.Models.Plate;

public class PlateRecognitionRequest
{
	[JsonPropertyName("rtsp_url")]
	public string RtspUrl { get; set; } = string.Empty;
}

public class PlateRecognitionResponse
{
	[JsonPropertyName("found")] public bool Found { get; set; }
	[JsonPropertyName("p1")] public string? P1 { get; set; }
	[JsonPropertyName("p2")] public string? P2 { get; set; }
	[JsonPropertyName("p3")] public string? P3 { get; set; }
	[JsonPropertyName("p4")] public string? P4 { get; set; }
	[JsonPropertyName("plate")] public string? Plate { get; set; }
	[JsonPropertyName("plate_confidence")] public double Confidence { get; set; }
	[JsonPropertyName("elapsed_ms")] public int ElapsedMs { get; set; }
}