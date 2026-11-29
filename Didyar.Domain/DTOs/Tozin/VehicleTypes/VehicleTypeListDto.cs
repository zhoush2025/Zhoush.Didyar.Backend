namespace Didyar.Domain.DTOs.Tozin.VehicleTypes;

public class VehicleTypeListDto
{
	public Guid VehicleTypeId { get; set; }
	public string Title { get; set; }
	public float? TozinPrice { get; set; }
	public string TozinPriceText { get; set; }
}
