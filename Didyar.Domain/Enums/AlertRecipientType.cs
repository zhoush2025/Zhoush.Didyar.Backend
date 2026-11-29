using System.ComponentModel.DataAnnotations;

namespace Didyar.Domain.Enums;

public enum AlertRecipientType
{
	Person = 1,       // شخص مشخص
	[Display(Name = "راننده وسیله نقلیه")]
	VehicleDriver = 2, // راننده خودروی مربوطه
	[Display(Name = "پرسنل")]
	Personnel = 3 // پرسنل مربوطه که تردد داشته
}
