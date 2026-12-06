using Didyar.Domain.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Didyar.Domain.Entities.Tozin;

public class WeighingPass
{
	public Guid WeighingPassId { get; set; }

	public Guid WeighingId { get; set; }

	public int Sequence { get; set; }

	public WeightKind Kind { get; set; }

	public decimal WeightKg { get; set; }

	public Guid? CargoTypeId { get; set; }

	public string? CargoTypeText { get; set; }

	public Guid StationId { get; set; }

	public string StationName { get; set; }

	public DateTime MeasuredDateTime { get; set; }

	public string OperatorName { get; set; }

	public bool IsManual { get; set; }

	public string? RawData { get; set; }

	public bool HasImage { get; set; }

	public string? ImageAddress { get; set; }


	[ForeignKey(nameof(WeighingId))]
	public virtual Weighing Weighing { get; set; }
}