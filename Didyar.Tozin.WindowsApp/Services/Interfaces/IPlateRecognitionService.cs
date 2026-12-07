using Didyar.Tozin.WindowsApp.Models.Plate;

namespace Didyar.Tozin.WindowsApp.Services.Interfaces;

public interface IPlateRecognitionService
{
	bool IsEnabled { get; }
	int IntervalMs { get; }

	/// <summary>خطا پرتاب نمی‌کند؛ در هر مشکلی null برمی‌گرداند.</summary>
	Task<PlateRecognitionResponse?> RecognizeAsync(string rtspUrl, CancellationToken ct = default);
}