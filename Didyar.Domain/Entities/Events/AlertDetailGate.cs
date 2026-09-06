using Didyar.Domain.Entities.Core;
using System.ComponentModel.DataAnnotations.Schema;

namespace Didyar.Domain.Entities.Events;

public class AlertDetailGate
{
	public Guid AlertDetailGateId { get; set; }

	public Guid AlertDetailId { get; set; }

	public Guid GateId { get; set; }


	[ForeignKey(nameof(AlertDetailId))]
	public virtual AlertDetail AlertDetail { get; set; }

	[ForeignKey(nameof(GateId))]
	public virtual Gate Gate { get; set; }
}
