namespace Didyar.Tozin.WindowsApp.Models.Stations;

public class StationQuery
{
	public string Filter { get; set; } = string.Empty;
	public int PageIndex { get; set; } = 1;
	public int PageSize { get; set; } = 1000;
}