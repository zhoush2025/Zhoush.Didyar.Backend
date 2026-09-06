using System.ComponentModel.DataAnnotations;

namespace Didyar.Domain.Enums;

public enum VehicleType
{
	[Display(Name = "سواری")]
	Car = 2,
	[Display(Name = "کامیون / وانت")]
	Truck = 7,
	[Display(Name = "اتوبوس")]
	Bus = 5,
	[Display(Name = "موتورسیکلت")]
	Motorcycle = 3
}
