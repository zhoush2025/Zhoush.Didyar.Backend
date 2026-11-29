namespace Didyar.Domain.Entities.Tozin;

public class VehicleType : BaseEntity
{
	public Guid VehicleTypeId { get; set; }

	public string Title { get; set; }

	public float? TozinPrice { get; set; }

	public Guid CompanyId { get; set; }
}
