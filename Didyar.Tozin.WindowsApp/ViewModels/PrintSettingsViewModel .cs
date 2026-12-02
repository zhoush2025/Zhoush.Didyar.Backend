using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Didyar.Tozin.WindowsApp.Data;
using Didyar.Tozin.WindowsApp.Models.Enums;
using Didyar.Tozin.WindowsApp.Models.Printing;
using Didyar.Tozin.WindowsApp.Models.Weighings;
using Didyar.Tozin.WindowsApp.Services.Interfaces;
using System.Collections.ObjectModel;
using System.Windows.Forms;

namespace Didyar.Tozin.WindowsApp.ViewModels;

public partial class PrintSettingsViewModel : ObservableObject
{
	private readonly IPrintSettingsStore _store;
	private readonly IPrintService _print;
	private readonly IWindowService _windows;
	private readonly IWeighingService _weighings;

	public PrintSettingsViewModel(
		IPrintSettingsStore store, IPrintService print,
		IWindowService windows, IWeighingService weighings)
	{
		_store = store;
		_print = print;
		_windows = windows;
		_weighings = weighings;

		try
		{
			foreach (var p in _print.GetPrinters())
				Printers.Add(p);
		}
		catch { /* سرویس چاپ ویندوز در دسترس نیست */ }

		var s = _store.Load();
		SelectedPrinter = s.PrinterName is { } name && Printers.Contains(name) ? name : null;
		Copies = Math.Clamp(s.Copies, 1, 20);

		try { TemplatePath = _print.TemplatePath; }
		catch (Exception ex) { TemplatePath = string.Empty; Message = $"ساخت قالب پیش‌فرض ممکن نشد: {ex.Message}"; }
	}

	public ObservableCollection<string> Printers { get; } = new();
	public string TemplatePath { get; }

	[ObservableProperty] private string? _selectedPrinter;
	[ObservableProperty] private int _copies = 1;
	[ObservableProperty] private bool _showPrintDialog;
	[ObservableProperty] private string? _message;

	public event Action<bool>? CloseRequested;

	[RelayCommand] private void IncreaseCopies() => Copies = Math.Min(20, Copies + 1);
	[RelayCommand] private void DecreaseCopies() => Copies = Math.Max(1, Copies - 1);

	[RelayCommand]
	private void Save()
	{
		try
		{
			_store.Save(new PrintSettings
			{
				PrinterName = SelectedPrinter,
				Copies = Copies
			});
			CloseRequested?.Invoke(true);
		}
		catch (Exception ex)
		{
			_windows.ShowMessage($"ذخیره‌ی تنظیمات ممکن نشد: {ex.Message}", "خطا", DialogKind.Error);
		}
	}

	[RelayCommand]
	private void EditTemplate()
	{
		try
		{
			_print.EditTemplate();
			Message = "بعد از ویرایش در Designer، فایل را Save کنید؛ چاپ بعدی قالب جدید را می‌خواند.";
		}
		catch (Exception ex)
		{
			_windows.ShowMessage($"باز کردن ویرایشگر ممکن نشد: {ex.Message}", "خطا", DialogKind.Error);
		}
	}

	[RelayCommand]
	private void ResetTemplate()
	{
		if (!_windows.Confirm(
			"قالب به حالت پیش‌فرض برگردد؟ تغییرات شما از بین می‌رود.",
			"بازنشانی قالب", DialogKind.Warning, confirmText: "بازنشانی"))
			return;

		try
		{
			_print.ResetTemplate();
			Message = "قالب به حالت پیش‌فرض برگشت.";
		}
		catch (Exception ex)
		{
			_windows.ShowMessage($"بازنشانی انجام نشد: {ex.Message}", "خطا", DialogKind.Error);
		}
	}

	/// <summary>پیش‌نمایش (PDF) با آخرین توزین ثبت‌شده.</summary>
	[RelayCommand]
	private async Task TestPrintAsync()
	{
		var sample = (await _weighings.SearchAsync(new WeighingSearchQuery
		{
			Statuses = new[] { WeighingStatus.Open, WeighingStatus.Completed },
			Take = 1
		})).FirstOrDefault();

		if (sample is null)
		{
			_windows.ShowMessage("هنوز توزینی برای تست ثبت نشده است.", "پیش‌نمایش", DialogKind.Info);
			return;
		}

		try { await _print.PreviewAsync(sample); }
		catch (Exception ex)
		{
			_windows.ShowMessage($"ساخت پیش‌نمایش ممکن نشد: {ex.Message}", "خطا", DialogKind.Error);
		}
	}
}