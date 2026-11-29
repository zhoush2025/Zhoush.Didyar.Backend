using Didyar.Tozin.WindowsApp.Data;
using Didyar.Tozin.WindowsApp.Models.Api;
using Didyar.Tozin.WindowsApp.Models.Common;
using Didyar.Tozin.WindowsApp.Services.Interfaces;

namespace Didyar.Tozin.WindowsApp.Services.Implementations;

public class BasicDataService : IBasicDataService
{
	private readonly IApiService _api;
	private readonly ILocalCatalogStore _local;

	public BasicDataService(IApiService api, ILocalCatalogStore local)
	{
		_api = api;
		_local = local;
	}

	public async Task<ApiResponse<List<BasicDataItem>>> GetItemsAsync(
		string basicDataType, CancellationToken ct = default)
	{
		var result = await _api.GetAsync<List<BasicDataItem>>($"BasicData/GetItemList/{basicDataType}", ct);

		if (result.IsSuccess && result.Data is not null)
		{
			await LocalDatabase.SafeWriteAsync(() => _local.SaveBasicData(basicDataType, result.Data, replaceAll: true));
			return result;
		}

		if (!result.IsNetworkError)
			return result;

		var local = await LocalDatabase.SafeReadAsync(() => _local.GetBasicData(basicDataType));
		return local is { Count: > 0 }
			? ApiResponse<List<BasicDataItem>>.Ok(local, fromLocal: true)
			: result;
	}

	public async Task<ApiResponse<Guid>> CreateAsync(string groupKey, string text, CancellationToken ct = default)
	{
		var request = new BasicDataCreateRequest
		{
			Text = text,
			Code = string.Empty, // کد را سرور تعیین می‌کند
			GroupKey = groupKey,
			IsPublic = false
		};

		var result = await _api.PostAsync<BasicDataCreateRequest, Guid>("BasicData/Create", request, ct);

		if (result.IsSuccess && result.Data != Guid.Empty)
		{
			await LocalDatabase.SafeWriteAsync(() =>
				_local.AddBasicData(groupKey, new BasicDataItem { Id = result.Data, Text = text }, isPendingSync: false));
			return result;
		}

		if (!result.IsNetworkError)
			return result;

		// آفلاین: با شناسه‌ی محلی ذخیره می‌شود و در مرحله‌ی همگام‌سازی به سرور ارسال خواهد شد
		var localId = Guid.NewGuid();
		var saved = await LocalDatabase.SafeWriteAsync(() =>
			_local.AddBasicData(groupKey, new BasicDataItem { Id = localId, Text = text }, isPendingSync: true));

		return saved ? ApiResponse<Guid>.Ok(localId, fromLocal: true) : result;
	}
}