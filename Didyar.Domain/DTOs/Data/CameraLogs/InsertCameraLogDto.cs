namespace Didyar.Domain.DTOs.Data.CameraLogs;

public class InsertCameraLogDto
{
	public int SqliteId { get; set; }

	public Guid CameraId { get; set; }

	public string Text { get; set; }

	public DateTime DateTime { get; set; }
}
