namespace Didyar.Domain.DTOs.Data.Dashboard;

public class DashboardDataDto
{
	public List<DashboardDataPersonDto> Persons { get; set; }
	public List<DashboardDataAreaDto> Areas { get; set; }
	public List<DashboardDataTrackPersonDto> TrackPersons { get; set; }
}