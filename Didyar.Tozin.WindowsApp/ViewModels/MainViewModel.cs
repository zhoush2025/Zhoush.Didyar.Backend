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
	private readonly AuthSession _session;
	private readonly ISyncService _sync;

	public MainViewModel(IAuthService auth, IWindowService windows, AuthSession session, ISyncService sync)
	{
		_auth = auth;
		_windows = windows;
		_session = session;
		_sync = sync;

		CurrentUserName = string.IsNullOrWhiteSpace(session.User?.FullName)
			? "کاربر"
			: session.User!.FullName;

		_session.Changed += OnSessionChanged;

		_clockTimer.Tick += (_, _) => UpdateClock();
		_clockTimer.Start();
		UpdateClock();
		RefreshPendingCount();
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

	/// <summary>true یعنی با ورود آفلاین (بدون توکن) وارد شده‌ایم؛ نشان «حالت آفلاین» را روشن می‌کند.</summary>
	public bool IsOffline => _session.IsOffline;

	/// <summary>تعداد موارد ثبت‌شده‌ی آفلاین که هنوز به سرور نرفته‌اند.</summary>
	[ObservableProperty]
	[NotifyPropertyChangedFor(nameof(HasPending))]
	private int _pendingCount;

	public bool HasPending => PendingCount > 0;

	private void OnSessionChanged() => OnPropertyChanged(nameof(IsOffline));

	private void RefreshPendingCount()
	{
		try { PendingCount = _sync.GetPendingCount(); }
		catch { PendingCount = 0; }
	}

	// هنگام بسته شدن پنجره صدا زده می‌شود: ساعت متوقف و اشتراک رویداد نشست آزاد می‌شود
	public void StopClock()
	{
		_clockTimer.Stop();
		_session.Changed -= OnSessionChanged;
	}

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

	[RelayCommand(CanExecute = nameof(CanRunWhenIdle))]
	private void Sync()
	{
		_windows.ShowDialog<SyncViewModel>();
		RefreshPendingCount();
	}

	//[RelayCommand]
	//private void CompletedWeighings() => _windows.ShowDialog<CompletedWeighingsViewModel>();

	//[RelayCommand]
	//private void PrintSettings() => _windows.ShowDialog<PrintSettingsViewModel>();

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