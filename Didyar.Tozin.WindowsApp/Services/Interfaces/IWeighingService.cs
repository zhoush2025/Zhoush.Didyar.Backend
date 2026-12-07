using Didyar.Tozin.WindowsApp.Data;
using Didyar.Tozin.WindowsApp.Models.Weighings;

namespace Didyar.Tozin.WindowsApp.Services.Interfaces;

/// <summary>ثبت توزین (فعلاً فقط لوکال). خطاها عمداً بیرون پرتاب می‌شوند تا کاربر ببیند.</summary>
public interface IWeighingService
{
	Task<Weighing?> FindOpenByPlateAsync(string plateKey);
	Task<Weighing?> FindLastByPlateAsync(string plateKey);
	Task<List<Weighing>> GetOpenAsync();
	Task<Weighing> SavePassAsync(Weighing header, WeighingPass pass, bool finalize);
	Task<Weighing> FinalizeAsync(Guid weighingId);
	Task<Weighing> UpdateOpenAsync(Weighing header, IReadOnlyList<WeighingPass> passes);
	Task CancelAsync(Guid weighingId);
	Task<List<Weighing>> SearchAsync(WeighingSearchQuery query);
	Task<WeighingCounts> GetCountsAsync(WeighingSearchQuery query);
	Task<string?> GetPassImageAsync(Guid passId);
}