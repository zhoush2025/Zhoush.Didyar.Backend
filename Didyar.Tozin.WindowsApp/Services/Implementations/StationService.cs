using Didyar.Tozin.WindowsApp.Models.Api;
using Didyar.Tozin.WindowsApp.Models.Stations;
using Didyar.Tozin.WindowsApp.Services.Interfaces;

namespace Didyar.Tozin.WindowsApp.Services.Implementations;

public class StationService : IStationService
{
	private readonly IApiService _api;

	public StationService(IApiService api)
	{
		_api = api;
	}

	public Task<ApiResponse<PagedResult<StationDto>>> GetStationsAsync(
		string filter = "", int pageIndex = 1, int pageSize = 100, CancellationToken ct = default)
	{
		var query = new StationQuery
		{
			Filter = filter,
			PageIndex = pageIndex,
			PageSize = pageSize
		};

		return _api.PostAsync<StationQuery, PagedResult<StationDto>>("Station/Get", query, ct);
	}
}