using Didyar.Tozin.WindowsApp.Data;
using Didyar.Tozin.WindowsApp.Models.Api;
using Didyar.Tozin.WindowsApp.Models.VehicleTypes;
using Didyar.Tozin.WindowsApp.Services.Interfaces;
using System.Globalization;

namespace Didyar.Tozin.WindowsApp.Services.Implementations;

public class VehicleTypeService : IVehicleTypeService
{
	private readonly IApiService _api;
	private readonly ILocalCatalogStore _local;

	public VehicleTypeService(IApiService api, ILocalCatalogStore local)
	{
		_api = api;
		_local = local;
	}

	public async Task<ApiResponse<PagedResult<VehicleTypeDto>>> GetVehicleTypesAsync(
		string filter = "", int pageIndex = 1, int pageSize = 100, CancellationToken ct = default)
	{
		var query = new VehicleTypeQuery { Filter = filter, PageIndex = pageIndex, PageSize = pageSize };
		var result = await _api.PostAsync<VehicleTypeQuery, PagedResult<VehicleTypeDto>>("VehicleType/Get", query, ct);

		if (result.IsSuccess && result.Data is not null)
		{
			var isFullSet = string.IsNullOrWhiteSpace(filter) && pageIndex == 1
				&& result.Data.TotalCount <= result.Data.Data.Count;

			await LocalDatabase.SafeWriteAsync(() => _local.SaveVehicleTypes(result.Data.Data, isFullSet));
			return result;
		}

		if (!result.IsNetworkError)
			return result;

		var local = await LocalDatabase.SafeReadAsync(() => _local.GetVehicleTypes(filter, pageIndex, pageSize));
		if (local is null || (local.Data.Count == 0 && string.IsNullOrWhiteSpace(filter)))
			return result;

		return ApiResponse<PagedResult<VehicleTypeDto>>.Ok(local, fromLocal: true);
	}

	public async Task<ApiResponse<Guid>> CreateAsync(string title, long tozinPrice, CancellationToken ct = default)
	{
		var request = new VehicleTypeCreateRequest { Title = title, TozinPrice = tozinPrice };
		var result = await _api.PostAsync<VehicleTypeCreateRequest, Guid>("VehicleType/Create", request, ct);

		if (result.IsSuccess && result.Data != Guid.Empty)
		{
			await LocalDatabase.SafeWriteAsync(() => _local.AddVehicleType(ToDto(result.Data, title, tozinPrice), isPendingSync: false));
			return result;
		}

		if (!result.IsNetworkError)
			return result;

		// آفلاین: با شناسه‌ی محلی ذخیره می‌شود و در مرحله‌ی همگام‌سازی به سرور ارسال خواهد شد
		var localId = Guid.NewGuid();
		var saved = await LocalDatabase.SafeWriteAsync(() => _local.AddVehicleType(ToDto(localId, title, tozinPrice), isPendingSync: true));

		return saved ? ApiResponse<Guid>.Ok(localId, fromLocal: true) : result;
	}

	private static VehicleTypeDto ToDto(Guid id, string title, long price) => new()
	{
		VehicleTypeId = id,
		Title = title,
		TozinPrice = price,
		TozinPriceText = $"{price.ToString("N0", CultureInfo.InvariantCulture)} تومان"
	};
}