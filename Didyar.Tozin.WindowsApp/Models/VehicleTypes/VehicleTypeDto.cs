namespace Didyar.Tozin.WindowsApp.Models.VehicleTypes;

public class VehicleTypeDto
{
	public Guid VehicleTypeId { get; set; }
	public string Title { get; set; } = string.Empty;
	public long TozinPrice { get; set; }
	public string TozinPriceText { get; set; } = string.Empty;
}
