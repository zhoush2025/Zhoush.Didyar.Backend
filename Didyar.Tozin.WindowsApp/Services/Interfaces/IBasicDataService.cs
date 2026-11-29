using Didyar.Tozin.WindowsApp.Models.Api;
using Didyar.Tozin.WindowsApp.Models.Common;

namespace Didyar.Tozin.WindowsApp.Services.Interfaces;

public interface IBasicDataService
{
	Task<ApiResponse<List<BasicDataItem>>> GetItemsAsync(string basicDataType, CancellationToken ct = default);

	/// <summary>ثبت یک آیتم جدید در تعاریف پایه؛ شناسه‌ی آیتم جدید را برمی‌گرداند.</summary>
	Task<ApiResponse<Guid>> CreateAsync(string groupKey, string text, CancellationToken ct = default);
}