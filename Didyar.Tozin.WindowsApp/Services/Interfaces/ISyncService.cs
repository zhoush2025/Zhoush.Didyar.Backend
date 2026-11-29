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
}