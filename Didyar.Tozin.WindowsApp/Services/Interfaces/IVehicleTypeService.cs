using Didyar.Tozin.WindowsApp.Models.Api;
using Didyar.Tozin.WindowsApp.Models.VehicleTypes;

namespace Didyar.Tozin.WindowsApp.Services.Interfaces;

public interface IVehicleTypeService
{
	Task<ApiResponse<PagedResult<VehicleTypeDto>>> GetVehicleTypesAsync(
		string filter = "", int pageIndex = 1, int pageSize = 100, CancellationToken ct = default);

	/// <summary>ثبت نوع وسیله‌ی جدید؛ شناسه‌ی آن را برمی‌گرداند.</summary>
	Task<ApiResponse<Guid>> CreateAsync(string title, long tozinPrice, CancellationToken ct = default);
}