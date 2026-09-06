using System.ComponentModel.DataAnnotations;

namespace Didyar.Domain.Enums;

public enum AlertItemType
{
	[Display(Name = "گروه")]
	Group = 0,

	// هشدار های پلاک خوان
	[Display(Name = "وسیله نقلیه")]
	Vehicle = 1,
	[Display(Name = "نوع خودرو")]
	VehicleType = 2,
	[Display(Name = "دسته بندی خودرو")]
	VehicleCategory = 3,
	[Display(Name = "نوع پلاک")]
	PlaqueType = 4,
	[Display(Name = "بدون پلاک")]
	WithoutPlaque = 5,

	// هشدار های تشخیص چهره
	[Display(Name = "پرسنل")]
	Person = 6,
	[Display(Name = "تردد ناشناس")]
	UnknownPerson = 7
}
