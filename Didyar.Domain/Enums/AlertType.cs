using System.ComponentModel.DataAnnotations;

namespace Didyar.Domain.Enums;

public enum AlertType
{
	[Display(Name = "ورود")]
	Enter,
	[Display(Name = "خروج")]
	Exit,
	[Display(Name = "تعداد تردد")]
	TrafficCount,
	[Display(Name = "مدت زمان حضور")]
	StayMinute
}
