using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Didyar.Domain.Enums;

// JsonConverter روی خود enum گذاشته شده تا serialization بقیه‌ی enum های پروژه تغییر نکند
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum WeighingStatus
{
	[Display(Name = "موقت")]
	Open,
	[Display(Name = "نهایی")]
	Completed,
	[Display(Name = "لغو شده")]
	Cancelled
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum WeightKind
{
	[Display(Name = "خالی")]
	Empty,
	[Display(Name = "پر")]
	Loaded
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum PaymentState
{
	[Display(Name = "نامشخص")]
	Unknown,
	[Display(Name = "پرداخت شده")]
	Paid,
	[Display(Name = "پرداخت نشده")]
	Unpaid
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum WeighingSyncResultStatus
{
	Created,
	Updated,
	Unchanged,
	Rejected
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum WeighingSummaryGroupBy
{
	Day,
	Station,
	CargoType,
	VehicleType,
	CompanyName,
	Payment,
	Operator
}