namespace Didyar.Domain.DTOs.Data.Dashboard;

public class DashboardDataTrackPersonDto
{
	public Guid TrackPersonId { get; set; }

	public string DateTime { get; set; }

	public Guid? PersonId { get; set; }

	public bool Enter { get; set; }

	public bool Exit { get; set; }
}