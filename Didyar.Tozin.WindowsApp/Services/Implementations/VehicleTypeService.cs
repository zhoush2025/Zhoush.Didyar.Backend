using Didyar.Tozin.WindowsApp.Models.Api;
using Didyar.Tozin.WindowsApp.Models.VehicleTypes;
using Didyar.Tozin.WindowsApp.Services.Interfaces;

namespace Didyar.Tozin.WindowsApp.Services.Implementations;

public class VehicleTypeService : IVehicleTypeService
{
	private readonly IApiService _api;

	public VehicleTypeService(IApiService api)
	{
		_api = api;
	}

	public Task<ApiResponse<PagedResult<VehicleTypeDto>>> GetVehicleTypesAsync(
		string filter = "", int pageIndex = 1, int pageSize = 100, CancellationToken ct = default)
	{
		var query = new VehicleTypeQuery { Filter = filter, PageIndex = pageIndex, PageSize = pageSize };
		return _api.PostAsync<VehicleTypeQuery, PagedResult<VehicleTypeDto>>("VehicleType/Get", query, ct);
	}

	public Task<ApiResponse<Guid>> CreateAsync(string title, long tozinPrice, CancellationToken ct = default)
	{
		var request = new VehicleTypeCreateRequest { Title = title, TozinPrice = tozinPrice };
		return _api.PostAsync<VehicleTypeCreateRequest, Guid>("VehicleType/Create", request, ct);
	}
}