namespace Didyar.Tozin.WindowsApp.Models.VehicleTypes;

public class VehicleTypeCreateRequest
{
	public string VehicleTypeId { get; set; } = string.Empty;
	public string Title { get; set; } = string.Empty;
	public long TozinPrice { get; set; }
}