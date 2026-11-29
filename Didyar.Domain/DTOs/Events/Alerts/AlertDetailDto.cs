using Didyar.Domain.Converters;
using Didyar.Domain.Enums;
using System.Text.Json.Serialization;

namespace Didyar.Domain.DTOs.Events.Alerts;

public class AlertDetailDto
{
	public AlertItemType ItemType { get; set; }

	[JsonConverter(typeof(FlexibleStringListConverter))]
	public List<string>? ItemIds { get; set; }

	public AlertType AlertType { get; set; }

	public List<Guid> GateIds { get; set; }

	public int? Threshold { get; set; }

	public AlertThresholdOperatorType? ThresholdOperator { get; set; }
}
