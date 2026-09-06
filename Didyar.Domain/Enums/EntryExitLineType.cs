using System.ComponentModel.DataAnnotations;

namespace Didyar.Domain.Enums;

public enum DirectionType
{
	[Display(Name = "حرکت به راست")]
	MovingRight,
	[Display(Name = "حرکت به چپ")]
	MovingLeft,
	[Display(Name = "حرکت به بالا")]
	MovingUpward,
	[Display(Name = "حرکت به پایین")]
	MovingDownward
}
