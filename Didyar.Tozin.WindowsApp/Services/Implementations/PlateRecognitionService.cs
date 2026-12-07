using Didyar.Tozin.WindowsApp.Helpers;
using Didyar.Tozin.WindowsApp.Models.Plate;
using Didyar.Tozin.WindowsApp.Services.Interfaces;
using System.Diagnostics;
using System.Net.Http;
using System.Net.Http.Json;

namespace Didyar.Tozin.WindowsApp.Services.Implementations;

public sealed class PlateRecognitionService : IPlateRecognitionService
{
	private readonly HttpClient _http;
	private readonly PlateRecognitionSettings _settings;

	public PlateRecognitionService(HttpClient http, PlateRecognitionSettings settings)
	{
		_http = http;
		_settings = settings;
	}

	public bool IsEnabled => _settings.Enabled && !string.IsNullOrWhiteSpace(_settings.Url);
	public int IntervalMs => Math.Max(500, _settings.IntervalSeconds * 1000);

	public async Task<PlateRecognitionResponse?> RecognizeAsync(string rtspUrl, CancellationToken ct = default)
	{
		if (!IsEnabled || string.IsNullOrWhiteSpace(rtspUrl))
			return null;

		try
		{
			using var response = await _http.PostAsJsonAsync(
				_settings.Url, new PlateRecognitionRequest { RtspUrl = rtspUrl },
				JsonDefaults.Options, ct);

			if (!response.IsSuccessStatusCode)
				return null;

			var result = await response.Content
				.ReadFromJsonAsync<PlateRecognitionResponse>(JsonDefaults.Options, ct);

			if (result is null || !result.Found || result.Confidence < _settings.MinConfidence)
				return null;

			return result;
		}
		catch (OperationCanceledException)
		{
			return null;
		}
		catch (Exception ex)
		{
			Debug.WriteLine($"[PlateAI] {ex.Message}");
			return null; // سرویس خاموش یا خطا ← فرم نباید متوجه شود
		}
	}
}