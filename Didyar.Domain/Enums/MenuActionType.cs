using System.ComponentModel.DataAnnotations;

namespace Didyar.Domain.Enums;

public enum MenuActionType
{
	[Display(Name = "افزودن")]
	Create = 0,
	[Display(Name = "نمایش")]
	Read = 1,
	[Display(Name = "ویرایش")]
	Update = 2,
	[Display(Name = "حذف")]
	Delete = 3
}
