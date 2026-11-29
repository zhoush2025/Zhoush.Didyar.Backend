namespace Didyar.Tozin.WindowsApp.Models.Stations;

public class StationDto
{
	public Guid StationId { get; set; }
	public string Name { get; set; } = string.Empty;
	public string? CameraRtsp { get; set; }
	public string? Description { get; set; }
	public string? Com { get; set; }
	public int BaudRate { get; set; }
	public int DataBits { get; set; }
}