using System.ComponentModel.DataAnnotations;

namespace Didyar.Domain.Enums;

public enum AlertThresholdOperatorType
{
	[Display(Name = "بیشتر از")]
	GreaterThan = 0,
	[Display(Name = "کمتر از")]
	LowerThan = 1
}
