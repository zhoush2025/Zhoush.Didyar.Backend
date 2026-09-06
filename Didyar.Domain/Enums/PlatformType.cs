using System.ComponentModel.DataAnnotations;

namespace Didyar.Domain.Enums;

public enum PlatformType
{
	[Display(Name = "وب")]
	Web = 0,
	[Display(Name = "اپلیکیشن")]
	Application = 1
}
