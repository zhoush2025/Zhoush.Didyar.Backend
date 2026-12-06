using Didyar.Tozin.WindowsApp.Models.Sync;

namespace Didyar.Tozin.WindowsApp.Services.Interfaces;

public interface ISyncService
{
	int GetPendingCount();
	DateTime? GetLastSyncUtc();
	void MarkSyncedNow();

	// ارسال موارد ثبت‌شده‌ی آفلاین
	Task<SyncOutcome> PushBasicDataAsync(CancellationToken ct = default);
	Task<SyncOutcome> PushVehicleTypesAsync(CancellationToken ct = default);

	// دریافت مجدد از سرور (نتیجه در دیتابیس لوکال ذخیره می‌شود)
	Task<SyncOutcome> PullStationsAsync(CancellationToken ct = default);
	Task<SyncOutcome> PullVehicleTypesAsync(CancellationToken ct = default);
	Task<SyncOutcome> PullBasicDataAsync(CancellationToken ct = default);

	// ───── توزین‌ها ─────
	Task<SyncOutcome> PushWeighingsAsync(CancellationToken ct = default);
	Task<SyncOutcome> PushWeighingImagesAsync(CancellationToken ct = default);
	Task<SyncOutcome> PullWeighingsAsync(CancellationToken ct = default);

	/// <summary>
	/// ارسال + تصاویر + دریافت، بی‌صدا و بدون پرتاب خطا (برای اجرای پس‌زمینه). اگر توکن یا اینترنت نباشد فوراً برمی‌گردد.
	/// تعداد تغییراتی که لازم است UI تازه شود را برمی‌گرداند.
	/// </summary>
	Task<int> SyncWeighingsQuietlyAsync(CancellationToken ct = default);
}