using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Didyar.Tozin.WindowsApp.Models.Enums;
using Didyar.Tozin.WindowsApp.Services.Implementations;
using Didyar.Tozin.WindowsApp.Services.Interfaces;
using System.Globalization;
using System.Windows.Threading;

namespace Didyar.Tozin.WindowsApp.ViewModels;

public partial class MainViewModel : ObservableObject
{
	private static readonly PersianCalendar Calendar = new();

	// DayOfWeek: Sunday = 0
	private static readonly string[] DayNames =
	{
		"یکشنبه", "دوشنبه", "سه‌شنبه", "چهارشنبه",
		"پنجشنبه", "جمعه", "شنبه"
	};

	private readonly DispatcherTimer _clockTimer = new() { Interval = TimeSpan.FromSeconds(1) };
	private readonly IAuthService _auth;
	private readonly IWindowService _windows;

	public MainViewModel(IAuthService auth, IWindowService windows, AuthSession session)
	{
		_auth = auth;
		_windows = windows;

		CurrentUserName = string.IsNullOrWhiteSpace(session.User?.FullName)
			? "کاربر"
			: session.User!.FullName;

		_clockTimer.Tick += (_, _) => UpdateClock();
		_clockTimer.Start();
		UpdateClock();
	}

	/// <summary>نام کاربر واردشده؛ بعد از Logout با ساخت MainViewModel جدید به‌روز می‌شود.</summary>
	public string CurrentUserName { get; }

	[ObservableProperty]
	private string _currentDateText = string.Empty;

	[ObservableProperty]
	private string _currentTimeText = string.Empty;

	[ObservableProperty]
	[NotifyCanExecuteChangedFor(nameof(SyncCommand))]
	[NotifyCanExecuteChangedFor(nameof(LogoutCommand))]
	private bool _isBusy;

	/// <summary>بعد از خروج تأییدشده، View این رویداد را می‌گیرد و پنجره را می‌بندد.</summary>
	public event Action? LogoutRequested;

	public void StopClock() => _clockTimer.Stop();

	private void UpdateClock()
	{
		var now = DateTime.Now;
		var dayName = DayNames[(int)now.DayOfWeek];

		CurrentDateText =
			$"{dayName}، {Calendar.GetYear(now):0000}/{Calendar.GetMonth(now):00}/{Calendar.GetDayOfMonth(now):00}";
		CurrentTimeText = now.ToString("HH:mm:ss", CultureInfo.InvariantCulture);
	}

	[RelayCommand]
	private void RegisterWeighing() => _windows.ShowDialog<RegisterWeighingViewModel>();

	//[RelayCommand]
	//private void CompletedWeighings() => _windows.ShowDialog<CompletedWeighingsViewModel>();

	//[RelayCommand]
	//private void PrintSettings() => _windows.ShowDialog<PrintSettingsViewModel>();

	[RelayCommand(CanExecute = nameof(CanRunWhenIdle))]
	private async Task SyncAsync()
	{
		IsBusy = true;
		try
		{
			// TODO: دریافت و همگام‌سازی اطلاعات از سرور (مثلاً await _syncService.SyncAsync())
			await Task.CompletedTask;
		}
		finally
		{
			IsBusy = false;
		}
	}

	[RelayCommand(CanExecute = nameof(CanRunWhenIdle))]
	private void Logout()
	{
		var confirmed = _windows.Confirm(
			"آیا می‌خواهید از حساب کاربری خارج شوید؟",
			"خروج از حساب",
			DialogKind.Warning,
			confirmText: "خروج",
			cancelText: "انصراف");

		if (!confirmed)
			return;

		_auth.Logout();
		LogoutRequested?.Invoke();
	}

	private bool CanRunWhenIdle() => !IsBusy;
}