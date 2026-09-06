namespace Didyar.Domain.DTOs.Data.Dashboard;

public class DashboardDataAreaDto
{
	public Guid AreaId { get; set; }

	public string Name { get; set; }

	public int EnterCount { get; set; }

	public int ExitCount { get; set; }
}
