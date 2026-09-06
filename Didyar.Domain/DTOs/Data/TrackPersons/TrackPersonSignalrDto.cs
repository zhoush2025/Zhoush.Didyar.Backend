namespace Didyar.Domain.DTOs.Data.TrackPersons;

public class TrackPersonSignalrDto
{
	public Guid CameraId { get; set; }

	public string PersonFullName { get; set; }

	public string CameraName { get; set; }

	public string DateTime { get; set; }

	public string Image { get; set; }

	public bool Enter { get; set; }

	public bool Exit { get; set; }
}
