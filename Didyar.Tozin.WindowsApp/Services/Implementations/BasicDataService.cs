using Didyar.Tozin.WindowsApp.Models.Api;
using Didyar.Tozin.WindowsApp.Models.Common;
using Didyar.Tozin.WindowsApp.Services.Interfaces;

namespace Didyar.Tozin.WindowsApp.Services.Implementations;

public class BasicDataService : IBasicDataService
{
	private readonly IApiService _api;

	public BasicDataService(IApiService api)
	{
		_api = api;
	}

	public Task<ApiResponse<List<BasicDataItem>>> GetItemsAsync(
		string basicDataType, CancellationToken ct = default)
		=> _api.GetAsync<List<BasicDataItem>>($"BasicData/GetItemList/{basicDataType}", ct);

	public Task<ApiResponse<Guid>> CreateAsync(string groupKey, string text, CancellationToken ct = default)
	{
		var request = new BasicDataCreateRequest
		{
			Text = text,
			Code = string.Empty, // کد را سرور تعیین می‌کند
			GroupKey = groupKey,
			IsPublic = false
		};

		return _api.PostAsync<BasicDataCreateRequest, Guid>("BasicData/Create", request, ct);
	}
}