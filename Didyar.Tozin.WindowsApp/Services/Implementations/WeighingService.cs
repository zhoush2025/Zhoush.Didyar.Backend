using Didyar.Tozin.WindowsApp.Data;
using Didyar.Tozin.WindowsApp.Models.Api;
using Didyar.Tozin.WindowsApp.Models.Weighings;
using Didyar.Tozin.WindowsApp.Services.Interfaces;

namespace Didyar.Tozin.WindowsApp.Services.Implementations;

public class WeighingService : IWeighingService
{
	private readonly ILocalWeighingStore _store;
	private readonly ISyncService _sync;
	private readonly IApiService _api;

	public WeighingService(ILocalWeighingStore store, ISyncService sync, IApiService api)
	{
		_store = store;
		_sync = sync;
		_api = api;
	}

	/// <summary>بعد از هر تغییر محلی، در پس‌زمینه و بدون انتظار به سرور می‌فرستد؛ آفلاین بودن هیچ مشکلی ایجاد نمی‌کند.</summary>
	private void PushInBackground() => _ = Task.Run(() => _sync.SyncWeighingsQuietlyAsync());

	public Task<Weighing?> FindOpenByPlateAsync(string plateKey) => Task.Run(() => _store.FindOpenByPlate(plateKey));

	public Task<Weighing?> FindLastByPlateAsync(string plateKey) =>
	Task.Run(() => _store.FindLastByPlate(plateKey));

	public Task<List<Weighing>> GetOpenAsync() => Task.Run(() => _store.GetOpenWeighings());

	public async Task<Weighing> SavePassAsync(Weighing header, WeighingPass pass, bool finalize)
	{
		var saved = await Task.Run(() => _store.SavePass(header, pass, finalize));
		PushInBackground();
		return saved;
	}

	public async Task<Weighing> FinalizeAsync(Guid weighingId)
	{
		var saved = await Task.Run(() => _store.Finalize(weighingId));
		PushInBackground();
		return saved;
	}

	public async Task<Weighing> UpdateOpenAsync(Weighing header, IReadOnlyList<WeighingPass> passes)
	{
		var saved = await Task.Run(() => _store.UpdateOpen(header, passes));
		PushInBackground();
		return saved;
	}

	public async Task CancelAsync(Guid weighingId)
	{
		await Task.Run(() => _store.Cancel(weighingId));
		PushInBackground();
	}

	public Task<List<Weighing>> SearchAsync(WeighingSearchQuery query) =>
		Task.Run(() => _store.Search(query));

	public Task<WeighingCounts> GetCountsAsync(WeighingSearchQuery query) =>
		Task.Run(() => _store.GetCounts(query));

	public async Task<string?> GetPassImageAsync(Guid passId)
	{
		var local = await Task.Run(() => _store.GetPassImage(passId));
		if (!string.IsNullOrEmpty(local))
			return local;

		// تصویر روی ایستگاه دیگری ثبت شده؛ از سرور گرفته و برای دفعات بعد در دیتابیس محلی نگه داشته می‌شود
		var result = await _api.GetAsync<string>($"Weighing/GetPassImage/{passId}");

		if (result.IsSuccess && !string.IsNullOrEmpty(result.Data))
		{
			var base64 = result.Data;
			await Task.Run(() => _store.SaveFetchedImage(passId, base64));
			return base64;
		}

		if (result.StatusCode == ResponseStatusCode.NotFound)
			return null;

		throw new InvalidOperationException(result.IsNetworkError
			? "این تصویر روی ایستگاه دیگری ثبت شده و برای دریافت آن باید به سرور وصل باشید."
			: result.GetErrorText());
	}
}