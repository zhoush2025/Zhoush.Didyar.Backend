using System.ComponentModel.DataAnnotations;

namespace Didyar.Domain.Enums;

public enum VehicleEventType
{
	[Display(Name = "مجاز")]
	Allowed,
	[Display(Name = "غیرمجاز")]
	NotAllowed
}
