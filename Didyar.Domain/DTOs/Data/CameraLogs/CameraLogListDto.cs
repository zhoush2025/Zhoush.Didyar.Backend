namespace Didyar.Domain.DTOs.Data.CameraLogs;

public class CameraLogListDto
{
	public Guid CameraLogId { get; set; }

	public Guid CameraId { get; set; }

	public string CameraName { get; set; }

	public string Text { get; set; }

	public DateTime DateTime { get; set; }

	public string DateTimeFa { get; set; }
}
