using Didyar.Tozin.WindowsApp.Data;
using Didyar.Tozin.WindowsApp.Models.Weighings;
using Didyar.Tozin.WindowsApp.Services.Interfaces;
using System.Diagnostics;
using System.Globalization;

namespace Didyar.Tozin.WindowsApp.Services.Implementations;

public sealed class ReceiptNumberService : IReceiptNumberService
{
	private const int BlockSize = 50;
	private const int LowWater = 10;

	private static readonly SemaphoreSlim Gate = new(1, 1);
	private static int _topUpRunning;

	private readonly IApiService _api;
	private readonly ILocalSyncStore _meta;
	private readonly ILocalWeighingStore _weighings;
	private readonly AuthSession _session;

	public ReceiptNumberService(
		IApiService api, ILocalSyncStore meta, ILocalWeighingStore weighings, AuthSession session)
	{
		_api = api;
		_meta = meta;
		_weighings = weighings;
		_session = session;
	}

	private string PoolKey => $"ReceiptPool:{_session.User?.CompanyId}";

	public async Task<string> PeekNextAsync()
	{
		await Gate.WaitAsync();
		try
		{
			var next = await Task.Run(() =>
			{
				var ranges = LoadRanges();
				return ranges.Count > 0 ? ranges[0].From : _weighings.GetMaxNumericReceipt() + 1;
			});
			return next.ToString(CultureInfo.InvariantCulture);
		}
		finally { Gate.Release(); }
	}

	public async Task MarkUsedAsync(string receiptNumber)
	{
		if (!long.TryParse(receiptNumber, NumberStyles.None, CultureInfo.InvariantCulture, out var n))
			return;

		await Gate.WaitAsync();
		try
		{
			await Task.Run(() =>
			{
				var result = new List<(long From, long To)>();
				var changed = false;

				foreach (var (from, to) in LoadRanges())
				{
					if (n < from || n > to) { result.Add((from, to)); continue; }

					changed = true;
					if (n > from) result.Add((from, n - 1));
					if (n < to) result.Add((n + 1, to));
				}

				if (changed)
					SaveRanges(result);
			});
		}
		finally { Gate.Release(); }
	}

	public async Task TopUpAsync(CancellationToken ct = default)
	{
		if (!_session.IsAuthenticated || Interlocked.Exchange(ref _topUpRunning, 1) == 1)
			return;

		try
		{
			long remaining;
			await Gate.WaitAsync(ct);
			try { remaining = await Task.Run(() => LoadRanges().Sum(r => r.To - r.From + 1), ct); }
			finally { Gate.Release(); }

			if (remaining >= LowWater)
				return;

			// درخواست شبکه بیرون از قفل است تا ثبت توزین معطل سرور نشود
			var result = await _api.PostAsync<ReserveReceiptNumbersRequest, ReceiptNumberRange>(
				"Weighing/ReserveReceiptNumbers", new ReserveReceiptNumbersRequest { Count = BlockSize }, ct);

			if (!result.IsSuccess || result.Data is not { } range || range.To < range.From)
				return;

			await Gate.WaitAsync(ct);
			try
			{
				await Task.Run(() =>
				{
					var ranges = LoadRanges();
					ranges.Add((range.From, range.To));
					SaveRanges(ranges);
				}, ct);
			}
			finally { Gate.Release(); }
		}
		catch (Exception ex)
		{
			Debug.WriteLine($"[Receipt] top-up failed: {ex}");
		}
		finally
		{
			Interlocked.Exchange(ref _topUpRunning, 0);
		}
	}

	// ذخیره‌ی بلوک‌ها در جدول Meta به شکل «101-150;300-349»
	private List<(long From, long To)> LoadRanges()
	{
		var list = new List<(long, long)>();
		var text = _meta.GetMeta(PoolKey);
		if (string.IsNullOrWhiteSpace(text))
			return list;

		foreach (var part in text.Split(';', StringSplitOptions.RemoveEmptyEntries))
		{
			var p = part.Split('-');
			if (p.Length == 2 &&
				long.TryParse(p[0], NumberStyles.None, CultureInfo.InvariantCulture, out var from) &&
				long.TryParse(p[1], NumberStyles.None, CultureInfo.InvariantCulture, out var to) && to >= from)
				list.Add((from, to));
		}

		return list.OrderBy(r => r.Item1).ToList();
	}

	private void SaveRanges(List<(long From, long To)> ranges) =>
		_meta.SetMeta(PoolKey, string.Join(';', ranges.Select(r => $"{r.From}-{r.To}")));
}