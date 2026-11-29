using Didyar.Tozin.WindowsApp.Models.Scale;

namespace Didyar.Tozin.WindowsApp.Services.Interfaces;

/// <summary>خواندن وزن از باسکول (سریال پورت). رویدادها روی ترد پس‌زمینه صدا زده می‌شوند، نه ترد UI.</summary>
public interface IScaleService : IDisposable
{
	/// <summary>هر فریم دریافتی از باسکول.</summary>
	event Action<ScaleReading>? WeightReceived;

	/// <summary>وضعیت اتصال: (وصل است؟، پیام خطا/توضیح).</summary>
	event Action<bool, string?>? ConnectionChanged;

	/// <summary>اتصال به پورت و شروع خواندن؛ در صورت قطع شدن، هر ۳ ثانیه خودکار دوباره تلاش می‌کند.</summary>
	void Start(SerialPortConfig config);

	void Stop();
}