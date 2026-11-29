namespace Didyar.Tozin.WindowsApp.Models.VehicleTypes;

public class VehicleTypeQuery
{
	public string Filter { get; set; } = string.Empty;
	public int PageIndex { get; set; } = 1;
	public int PageSize { get; set; } = 1000;
}
