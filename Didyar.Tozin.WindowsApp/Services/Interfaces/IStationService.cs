using Didyar.Tozin.WindowsApp.Models.Api;
using Didyar.Tozin.WindowsApp.Models.Stations;

namespace Didyar.Tozin.WindowsApp.Services.Interfaces;

public interface IStationService
{
	Task<ApiResponse<PagedResult<StationDto>>> GetStationsAsync(
		string filter = "", int pageIndex = 1, int pageSize = 100, CancellationToken ct = default);
}
