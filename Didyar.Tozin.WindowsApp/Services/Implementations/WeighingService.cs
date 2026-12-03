using Didyar.Tozin.WindowsApp.Data;
using Didyar.Tozin.WindowsApp.Models.Weighings;
using Didyar.Tozin.WindowsApp.Services.Interfaces;

namespace Didyar.Tozin.WindowsApp.Services.Implementations;

public class WeighingService : IWeighingService
{
	private readonly ILocalWeighingStore _store;

	public WeighingService(ILocalWeighingStore store) => _store = store;

	public Task<Weighing?> FindOpenByPlateAsync(string plateKey) => Task.Run(() => _store.FindOpenByPlate(plateKey));

	public Task<List<Weighing>> GetOpenAsync() => Task.Run(() => _store.GetOpenWeighings());

	public Task<Weighing> SavePassAsync(Weighing header, WeighingPass pass, bool finalize) =>
		Task.Run(() => _store.SavePass(header, pass, finalize));

	public Task<Weighing> FinalizeAsync(Guid weighingId) => Task.Run(() => _store.Finalize(weighingId));

	public Task<Weighing> UpdateOpenAsync(Weighing header, IReadOnlyList<WeighingPass> passes) =>
	Task.Run(() => _store.UpdateOpen(header, passes));

	public Task<string?> GetPassImageAsync(Guid passId) => Task.Run(() => _store.GetPassImage(passId));

	public Task CancelAsync(Guid weighingId) => Task.Run(() => _store.Cancel(weighingId));

	public Task<List<Weighing>> SearchAsync(WeighingSearchQuery query) =>
	Task.Run(() => _store.Search(query));

	public Task<WeighingCounts> GetCountsAsync(WeighingSearchQuery query) =>
		Task.Run(() => _store.GetCounts(query));
}