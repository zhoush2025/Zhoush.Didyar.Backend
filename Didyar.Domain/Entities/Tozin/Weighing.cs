using Didyar.Domain.Enums;

namespace Didyar.Domain.Entities.Tozin;

public class Weighing : BaseEntity
{
	public Guid WeighingId { get; set; }

	public Guid CompanyId { get; set; }

	public WeighingStatus Status { get; set; }

	public string PlateP1 { get; set; }

	public string PlateP2 { get; set; }

	public string PlateP3 { get; set; }

	public string PlateP4 { get; set; }

	/// <summary>
	/// "{P1}-{P2}-{P3}-{P4}"
	/// </summary>
	public string PlateKey { get; set; }

	public string DriverName { get; set; }

	public string DriverPhone { get; set; }

	/// <summary>
	/// شرکت مشتری (TozinCompany) - با CompanyId که tenant است اشتباه نشود
	/// </summary>
	public string CompanyName { get; set; }

	public Guid? VehicleTypeId { get; set; }

	public string? VehicleTypeTitle { get; set; }

	public string ReceiptNumber { get; set; }

	public string Serial { get; set; }

	public long AmountToman { get; set; }

	public PaymentState Payment { get; set; }

	public string OperatorName { get; set; }

	public DateTime RegisterDateTime { get; set; }

	public DateTime ClientUpdateDateTime { get; set; }

	public DateTime? CompleteDateTime { get; set; }

	public long ServerVersion { get; set; }

	public Guid? ModifiedByDeviceId { get; set; }

	public Guid? ReceivedByUserId { get; set; }

	public byte[]? RowVersion { get; set; }


	public virtual ICollection<WeighingPass> Passes { get; set; } = new List<WeighingPass>();
}