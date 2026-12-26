using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Didyar.Tozin.WindowsApp.Helpers;
using Didyar.Tozin.WindowsApp.Services.Interfaces;
using System.Diagnostics;
using System.Windows;

namespace Didyar.Tozin.WindowsApp.ViewModels;

/// <summary>پلاک‌خوان خودکار: کاملاً پس‌زمینه و فقط وقتی کاربر چیزی ننوشته باشد روی فرم می‌نشیند.</summary>
public partial class RegisterWeighingViewModel
{
	private IPlateRecognitionService? _plateAi;
	private CancellationTokenSource? _plateAiCts;

	/// <summary>true = بخشی از پلاک را کاربر خودش نوشته؛ پلاک‌خوان دیگر دست نمی‌زند.</summary>
	private bool _plateTouchedByUser;

	/// <summary>true = همین الان خود پلاک‌خوان در حال نوشتن در فرم است.</summary>
	private bool _isApplyingAiPlate;

	[ObservableProperty] private bool _isPlateAutoDetected;

	public void AttachPlateAi(IPlateRecognitionService service) => _plateAi = service;

	private bool HasAnyPlateText =>
		!string.IsNullOrEmpty(PlateP1) || !string.IsNullOrEmpty(PlateP2) ||
		!string.IsNullOrEmpty(PlateP3) || !string.IsNullOrEmpty(PlateP4);

	/// <summary>از OnPlateChanged صدا زده می‌شود تا بفهمیم تغییر از طرف کاربر بوده یا پلاک‌خوان.</summary>
	private void TrackPlateEdit()
	{
		if (_isApplyingAiPlate)
			return;

		// کاربر تایپ کرد ← قفل. اگر همه‌ی پلاک را پاک کرد، دوباره آزاد می‌شود.
		_plateTouchedByUser = HasAnyPlateText;
		IsPlateAutoDetected = false;
	}

	private void StartPlateAi()
	{
		if (_plateAi is null || !_plateAi.IsEnabled || _plateAiCts is not null || _isClosed)
			return;

		var cts = new CancellationTokenSource();
		_plateAiCts = cts;
		_ = PlateAiLoopAsync(cts.Token);
	}

	private void StopPlateAi()
	{
		_plateAiCts?.Cancel();
		_plateAiCts = null;
	}

	private async Task PlateAiLoopAsync(CancellationToken ct)
	{
		try
		{
			while (!ct.IsCancellationRequested && !_isClosed)
			{
				await Task.Delay(_plateAi!.IntervalMs, ct);

				// شرایط اجرا: دوربین تعریف شده، کاربر پلاک ننوشته، توزین باز به فرم وصل نیست، ثبت در جریان نیست
				var rtsp = SelectedStation?.CameraRtsp;
				if (string.IsNullOrWhiteSpace(rtsp) || _plateTouchedByUser ||
					HasActiveWeighing || IsSaving || CurrentPlateKey is not null)
					continue;

				var result = await _plateAi.RecognizeAsync(rtsp, ct);
				if (result is null || ct.IsCancellationRequested)
					continue;

				var p1 = DigitHelper.NormalizeDigits(result.P1);
				var p3 = DigitHelper.NormalizeDigits(result.P3);
				var p4 = DigitHelper.NormalizeDigits(result.P4);
				var p2 = NormalizePlateLetter(result.P2);

				if (!PlateHelper.IsComplete(p1, p2, p3, p4))
					continue;

				// در فاصله‌ی انتظار جواب، ممکن است کاربر شروع به تایپ کرده باشد
				await Application.Current.Dispatcher.InvokeAsync(() =>
				{
					if (_isClosed || _plateTouchedByUser || HasAnyPlateText || IsSaving)
						return;

					ApplyAiPlate(p1, p2, p3, p4);
				});
			}
		}
		catch (OperationCanceledException) { }
		catch (Exception ex)
		{
			Debug.WriteLine($"[PlateAI] loop stopped: {ex}");
		}
	}

	private void ApplyAiPlate(string p1, string p2, string p3, string p4)
	{
		_detachedPlateKey = null;
		_isApplyingAiPlate = true;
		try
		{
			// ابتدا ریست جستجوی خودکار را غیرفعال می‌کنیم و بعد یک‌بار جستجو را صدا می‌زنیم
			_isApplyingWeighing = true;
			PlateP1 = p1;
			PlateP2 = p2;
			PlateP3 = p3;
			PlateP4 = p4;
		}
		finally
		{
			_isApplyingWeighing = false;
			_isApplyingAiPlate = false;
		}

		IsPlateAutoDetected = true;

		// پیدا کردن توزین باز / پروفایل قبلی راننده، مثل وقتی که پلاک دستی وارد می‌شد
		_ = SyncActiveWithPlateAsync();
	}

	/// <summary>حرف‌های عربی/لاتین سرویس را با حرف‌های مجاز IranianPlateControl هماهنگ می‌کند.</summary>
	private static string NormalizePlateLetter(string? letter)
	{
		var l = (letter ?? string.Empty).Trim();
		return l switch
		{
			"ا" or "أ" => "الف",
			"ي" => "ی",
			"ك" => "ک",
			"d" or "D" => "D",
			"s" or "S" => "S",
			_ => l
		};
	}

	/// <summary>بعد از پاک‌کردن فرم، پلاک‌خوان برای خودروی بعدی دوباره آزاد می‌شود.</summary>
	private void ResetPlateAiState()
	{
		_plateTouchedByUser = false;
		IsPlateAutoDetected = false;
	}

	[ObservableProperty]
	[NotifyCanExecuteChangedFor(nameof(RefreshPlateCommand))]
	private bool _isPlateRefreshing;

	private bool CanRefreshPlate() =>
		!IsPlateRefreshing && !IsSaving && !_isClosed &&
		_plateAi is { IsEnabled: true } &&
		!string.IsNullOrWhiteSpace(SelectedStation?.CameraRtsp);

	/// <summary>یک بار تشخیص پلاک را به‌صورت دستی اجرا می‌کند و نتیجه را (حتی اگر پلاک پر باشد) جایگزین می‌کند.</summary>
	[RelayCommand(CanExecute = nameof(CanRefreshPlate))]
	private async Task RefreshPlateAsync()
	{
		var rtsp = SelectedStation?.CameraRtsp;
		if (_plateAi is null || string.IsNullOrWhiteSpace(rtsp))
			return;

		IsPlateRefreshing = true;
		try
		{
			var result = await _plateAi.RecognizeAsync(rtsp);
			if (_isClosed)
				return;

			if (result is null)
			{
				SetNotice("پلاکی از تصویر دوربین تشخیص داده نشد.", isError: true);
				return;
			}

			var p1 = DigitHelper.NormalizeDigits(result.P1);
			var p3 = DigitHelper.NormalizeDigits(result.P3);
			var p4 = DigitHelper.NormalizeDigits(result.P4);
			var p2 = NormalizePlateLetter(result.P2);

			if (!PlateHelper.IsComplete(p1, p2, p3, p4))
			{
				SetNotice("پلاک تشخیص داده‌شده کامل نبود؛ دوباره تلاش کنید.", isError: true);
				return;
			}

			// کاربر خودش درخواست داده، پس قفل «دست‌زدن کاربر» کنار می‌رود
			_plateTouchedByUser = false;
			Notice = null;
			ApplyAiPlate(p1, p2, p3, p4);
		}
		finally
		{
			IsPlateRefreshing = false;
		}
	}
}