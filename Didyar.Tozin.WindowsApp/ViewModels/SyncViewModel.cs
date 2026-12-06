using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Didyar.Tozin.WindowsApp.Data;
using Didyar.Tozin.WindowsApp.Helpers;
using Didyar.Tozin.WindowsApp.Models.Sync;
using Didyar.Tozin.WindowsApp.Services.Implementations;
using Didyar.Tozin.WindowsApp.Services.Interfaces;
using System.Collections.ObjectModel;

namespace Didyar.Tozin.WindowsApp.ViewModels;

public partial class SyncViewModel : ObservableObject
{
	private readonly ISyncService _sync;
	private readonly IAuthService _auth;
	private readonly AuthSession _session;

	public SyncViewModel(ISyncService sync, IAuthService auth, AuthSession session)
	{
		_sync = sync;
		_auth = auth;
		_session = session;

		Steps = new ObservableCollection<SyncStepItem>
		{
			new("ارسال تعاریف پایه (نوع بار و ...)", true, _sync.PushBasicDataAsync),
			new("ارسال انواع وسیله نقلیه", true, _sync.PushVehicleTypesAsync),
			new("ارسال توزین‌ها", true, _sync.PushWeighingsAsync),
			new("ارسال تصاویر دوربین", true, _sync.PushWeighingImagesAsync),
			new("دریافت ایستگاه‌ها", false, _sync.PullStationsAsync),
			new("دریافت انواع وسیله نقلیه", false, _sync.PullVehicleTypesAsync),
			new("دریافت تعاریف پایه (نوع بار و ...)", false, _sync.PullBasicDataAsync),
			new("دریافت توزین‌های سایر ایستگاه‌ها", false, _sync.PullWeighingsAsync)
		};

		Username = session.Username ?? string.Empty;
		NeedsLogin = session.IsOffline;
		RefreshInfo();
	}

	public ObservableCollection<SyncStepItem> Steps { get; }

	// ───────────────────────── وضعیت کلی ─────────────────────────

	[ObservableProperty]
	[NotifyPropertyChangedFor(nameof(IsOnlineSession))]
	[NotifyCanExecuteChangedFor(nameof(SyncAllCommand))]
	[NotifyCanExecuteChangedFor(nameof(PushOnlyCommand))]
	[NotifyCanExecuteChangedFor(nameof(PullOnlyCommand))]
	[NotifyCanExecuteChangedFor(nameof(LoginCommand))]
	private bool _needsLogin;

	public bool IsOnlineSession => !NeedsLogin;

	[ObservableProperty]
	[NotifyPropertyChangedFor(nameof(CanClose))]
	[NotifyCanExecuteChangedFor(nameof(SyncAllCommand))]
	[NotifyCanExecuteChangedFor(nameof(PushOnlyCommand))]
	[NotifyCanExecuteChangedFor(nameof(PullOnlyCommand))]
	private bool _isBusy;

	/// <summary>وسط ارسال/دریافت نباید پنجره بسته شود.</summary>
	public bool CanClose => !IsBusy;

	[ObservableProperty]
	[NotifyPropertyChangedFor(nameof(HasPending))]
	private int _pendingCount;

	public bool HasPending => PendingCount > 0;

	[ObservableProperty] private string _lastSyncText = "هرگز";
	[ObservableProperty] private string? _resultMessage;
	[ObservableProperty] private bool _resultIsError;

	// ───────────────────────── ورود مجدد (گرفتن توکن) ─────────────────────────

	[ObservableProperty]
	[NotifyCanExecuteChangedFor(nameof(LoginCommand))]
	private string _username = string.Empty;

	[ObservableProperty]
	[NotifyCanExecuteChangedFor(nameof(LoginCommand))]
	private string _password = string.Empty;

	[ObservableProperty]
	[NotifyCanExecuteChangedFor(nameof(LoginCommand))]
	private bool _isLoggingIn;

	[ObservableProperty] private string? _loginError;

	private bool CanLogin() =>
		NeedsLogin && !IsLoggingIn && !IsBusy &&
		!string.IsNullOrWhiteSpace(Username) && !string.IsNullOrWhiteSpace(Password);

	[RelayCommand(CanExecute = nameof(CanLogin))]
	private async Task LoginAsync()
	{
		LoginError = null;

		var username = Username.Trim();
		if (!string.IsNullOrEmpty(_session.Username) &&
			!string.Equals(username, _session.Username, StringComparison.OrdinalIgnoreCase))
		{
			LoginError = "برای ادامه باید با همان کاربری که وارد برنامه شده‌اید وارد شوید.";
			return;
		}

		IsLoggingIn = true;
		try
		{
			var result = await _auth.LoginAsync(username, Password, false);

			if (result.IsSuccess && !result.IsFromLocal)
			{
				// توکن گرفته شد؛ نشست دیگر آفلاین نیست
				NeedsLogin = false;
				Password = string.Empty;
			}
			else if (result.IsSuccess)
			{
				LoginError = "ارتباط با سرور برقرار نیست؛ بعد از وصل شدن اینترنت دوباره تلاش کنید.";
			}
			else
			{
				LoginError = result.GetErrorText();
			}
		}
		finally
		{
			IsLoggingIn = false;
		}
	}

	// ───────────────────────── همگام‌سازی ─────────────────────────

	private bool CanSync() => !IsBusy && !NeedsLogin;

	[RelayCommand(CanExecute = nameof(CanSync))]
	private Task SyncAllAsync() => RunAsync(push: true, pull: true);

	[RelayCommand(CanExecute = nameof(CanSync))]
	private Task PushOnlyAsync() => RunAsync(push: true, pull: false);

	[RelayCommand(CanExecute = nameof(CanSync))]
	private Task PullOnlyAsync() => RunAsync(push: false, pull: true);

	private async Task RunAsync(bool push, bool pull)
	{
		IsBusy = true;
		ResultMessage = null;
		ResultIsError = false;

		try
		{
			var selected = Steps.Where(s => s.IsPush ? push : pull).ToList();

			foreach (var step in Steps)
			{
				if (selected.Contains(step))
					step.Reset();
				else
					step.Set(SyncStepStatus.Skipped, "در این اجرا انجام نمی‌شود");
			}

			var networkDown = false;

			foreach (var step in selected)
			{
				if (networkDown)
				{
					step.Set(SyncStepStatus.Skipped, "به‌دلیل قطع ارتباط انجام نشد");
					continue;
				}

				step.Set(SyncStepStatus.Running, "در حال انجام…");

				SyncOutcome outcome;
				try
				{
					outcome = await step.Run(default);
				}
				catch (Exception ex)
				{
					outcome = SyncOutcome.Fail(ex.Message);
				}

				step.Set(outcome.Status, outcome.Message);
				networkDown |= outcome.NetworkDown;
			}

			// اگر همه‌ی مراحل دریافت موفق بودند، زمان آخرین همگام‌سازی ثبت می‌شود
			var pullSteps = selected.Where(s => !s.IsPush).ToList();
			if (pullSteps.Count > 0 && pullSteps.All(s => s.Status == SyncStepStatus.Done))
				await LocalDatabase.SafeWriteAsync(_sync.MarkSyncedNow);

			RefreshInfo();

			if (networkDown)
			{
				ResultIsError = true;
				ResultMessage = "ارتباط با سرور برقرار نیست؛ اینترنت را بررسی کنید و دوباره تلاش کنید.";
			}
			else if (selected.Any(s => s.Status == SyncStepStatus.Failed))
			{
				ResultIsError = true;
				ResultMessage = "بعضی مراحل ناموفق بود؛ جزئیات را در لیست بالا ببینید.";
			}
			else if (selected.Any(s => s.Status == SyncStepStatus.Warning))
			{
				ResultIsError = true;
				ResultMessage = "عملیات انجام شد ولی بعضی موارد ارسال نشدند؛ جزئیات را در لیست بالا ببینید.";
			}
			else
			{
				ResultMessage = "همگام‌سازی با موفقیت انجام شد.";
			}
		}
		finally
		{
			IsBusy = false;
		}
	}

	private void RefreshInfo()
	{
		try
		{
			PendingCount = _sync.GetPendingCount();

			LastSyncText = _sync.GetLastSyncUtc() is { } utc
				? PersianDateHelper.FormatDateTime(utc.ToLocalTime())
				: "هرگز";
		}
		catch
		{
			// خطای دیتابیس نباید فرم را خراب کند
		}
	}
}