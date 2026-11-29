using Didyar.Tozin.WindowsApp.Data;
using Didyar.Tozin.WindowsApp.Models.Api;
using Didyar.Tozin.WindowsApp.Models.Stations;
using Didyar.Tozin.WindowsApp.Services.Interfaces;

namespace Didyar.Tozin.WindowsApp.Services.Implementations;

public class StationService : IStationService
{
	private readonly IApiService _api;
	private readonly ILocalCatalogStore _local;

	public StationService(IApiService api, ILocalCatalogStore local)
	{
		_api = api;
		_local = local;
	}

	public async Task<ApiResponse<PagedResult<StationDto>>> GetStationsAsync(
		string filter = "", int pageIndex = 1, int pageSize = 100, CancellationToken ct = default)
	{
		var query = new StationQuery
		{
			Filter = filter,
			PageIndex = pageIndex,
			PageSize = pageSize
		};

		var result = await _api.PostAsync<StationQuery, PagedResult<StationDto>>("Station/Get", query, ct);

		if (result.IsSuccess && result.Data is not null)
		{
			// اگر کل لیست آمده، نسخه‌ی لوکال را کامل جایگزین می‌کنیم؛ وگرنه فقط اضافه/به‌روز
			var isFullSet = string.IsNullOrWhiteSpace(filter) && pageIndex == 1
				&& result.Data.TotalCount <= result.Data.Data.Count;

			await LocalDatabase.SafeWriteAsync(() => _local.SaveStations(result.Data.Data, isFullSet));
			return result;
		}

		if (!result.IsNetworkError)
			return result;

		var local = await LocalDatabase.SafeReadAsync(() => _local.GetStations(filter, pageIndex, pageSize));
		if (local is null || (local.Data.Count == 0 && string.IsNullOrWhiteSpace(filter)))
			return result;

		return ApiResponse<PagedResult<StationDto>>.Ok(local, fromLocal: true);
	}
}