using Didyar.Domain.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Didyar.Domain.Entities.Events;

public class AlertDetail
{
	public Guid AlertDetailId { get; set; }

	public Guid AlertId { get; set; }

	public AlertItemType ItemType { get; set; }

	public string? ItemId { get; set; }

	public AlertType AlertType { get; set; }

	public int? Threshold { get; set; }

	public AlertThresholdOperatorType? ThresholdOperator { get; set; }


	[ForeignKey(nameof(AlertId))]
	public virtual Alert Alert { get; set; }


	public virtual List<AlertDetailGate> Gates { get; set; }
}
