using Didyar.Domain.DTOs.Data.PlaqueDetections;
using Didyar.Domain.DTOs.Events.Alerts;
using Didyar.Domain.Enums;

namespace Didyar.Application.Utils;

public static class AlertHelper
{
	public static string GetPlaqueAlertText(DetectedPlaqueEventDto model, AlertQueueItem alert)
	{
		string message = "";
		switch (model.AlertType)
		{
			case AlertType.Enter:
				if(alert.PlaqueItem!.WithoutPlaque == true)
				{
					message = $"هشدار ورود به {model.GateName}: وسیله نقلیه بدون پلاک";
				}
				else
				{
					message = $"هشدار ورود به {model.GateName}: {alert.PlaqueItem!.P1} {alert.PlaqueItem!.P2} {alert.PlaqueItem!.P3} ایران {alert.PlaqueItem!.P4}";
				}
				break;
			case AlertType.Exit:
				if (alert.PlaqueItem!.WithoutPlaque == true)
				{
					message = $"هشدار خروج از {model.GateName}: وسیله نقلیه بدون پلاک";
				}
				else
				{
					message = $"هشدار خروج از {model.GateName}: {alert.PlaqueItem!.P1} {alert.PlaqueItem!.P2} {alert.PlaqueItem!.P3} ایران {alert.PlaqueItem!.P4}";
				}
				break;
			case AlertType.TrafficCount:
				message = $"هشدار تردد بیشتر از آستانه در {model.GateName}: {alert.PlaqueItem!.P1} {alert.PlaqueItem!.P2} {alert.PlaqueItem!.P3} ایران {alert.PlaqueItem!.P4}, تعداد تردد: {model.TrafficCount}";
				break;
			case AlertType.StayMinute:
				message = $"هشدار مدت زمان حضور بیشتر از آستانه در {model.GateName}: {alert.PlaqueItem!.P1} {alert.PlaqueItem!.P2} {alert.PlaqueItem!.P3} ایران {alert.PlaqueItem!.P4}, مدت زمان حضور: {model.StayMinutes}";
				break;
		}

		return message;
	}
}
