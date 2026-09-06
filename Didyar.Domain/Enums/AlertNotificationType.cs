using System.ComponentModel.DataAnnotations;

namespace Didyar.Domain.Enums;

public enum AlertNotificationTypes
{
	[Display(Name = "پیامک")]
	SMS = 0,
	[Display(Name = "ایمیل")]
	Email = 1,
	[Display(Name = "پوش نوتیفیکیشن")]
	PushNotification = 2,
	[Display(Name = "تلگرام")]
	Telgram = 3,
	[Display(Name = "پیام رسان بله")]
	Bale = 4,
}
