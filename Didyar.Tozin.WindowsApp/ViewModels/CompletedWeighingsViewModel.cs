using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Didyar.Tozin.WindowsApp.Helpers;
using Didyar.Tozin.WindowsApp.Models.Enums;
using Didyar.Tozin.WindowsApp.Models.Weighings;
using Didyar.Tozin.WindowsApp.Services.Interfaces;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;

namespace Didyar.Tozin.WindowsApp.ViewModels;

/// <summary>لیست توزین‌های موقت و نهایی با فیلتر وضعیت، بازه‌ی زمانی، پلاک، پرداخت و جستجوی متنی.</summary>
public partial class CompletedWeighingsViewModel : ObservableObject
{
	private const int PageSize = 300;
	private static readonly PersianCalendar Persian = new();

	private readonly IWeighingService _weighings;
	private readonly IWindowService _windows;
	private CancellationTokenSource? _reloadCts;
	private readonly IPrintService _print;
	private readonly ISyncService _sync;
	private bool _isClosed;

	/// <summary>هنگام پاک‌کردن گروهی فیلترها، فقط یک بار در آخر بارگذاری می‌شود.</summary>
	private bool _isResetting;

	public CompletedWeighingsViewModel(IWeighingService weighings, IWindowService windows, IPrintService print, ISyncService sync)
	{
		_weighings = weighings;
		_windows = windows;
		_print = print;
		_sync = sync;
	}

	public ObservableCollection<WeighingListItem> Items { get; } = new();

	// ───────────────────────── فیلترها ─────────────────────────

	// 1) متن آزاد
	[ObservableProperty]
	[NotifyPropertyChangedFor(nameof(HasSearchText))]
	private string _searchText = string.Empty;

	public bool HasSearchText => !string.IsNullOrEmpty(SearchText);
	partial void OnSearchTextChanged(string value) => FilterChanged();

	// 2) وضعیت (چهار چیپ هم‌گروه)
	[ObservableProperty] private bool _filterAll = true;
	[ObservableProperty] private bool _filterOpen;
	[ObservableProperty] private bool _filterCompleted;
	[ObservableProperty] private bool _filterCancelled;

	partial void OnFilterAllChanged(bool value) { if (value) FilterChanged(); }
	partial void OnFilterOpenChanged(bool value) { if (value) FilterChanged(); }
	partial void OnFilterCompletedChanged(bool value) { if (value) FilterChanged(); }
	partial void OnFilterCancelledChanged(bool value) { if (value) FilterChanged(); }

	// 3) پلاک (همان چهار بخش IranianPlateControl)
	[ObservableProperty] private string _plateP1 = string.Empty;
	[ObservableProperty] private string _plateP2 = string.Empty;
	[ObservableProperty] private string _plateP3 = string.Empty;
	[ObservableProperty] private string _plateP4 = string.Empty;

	partial void OnPlateP1Changed(string value) => FilterChanged();
	partial void OnPlateP2Changed(string value) => FilterChanged();
	partial void OnPlateP3Changed(string value) => FilterChanged();
	partial void OnPlateP4Changed(string value) => FilterChanged();

	public bool HasPlateFilter =>
		!string.IsNullOrEmpty(PlateP1) || !string.IsNullOrEmpty(PlateP2) ||
		!string.IsNullOrEmpty(PlateP3) || !string.IsNullOrEmpty(PlateP4);

	// 4) پرداخت
	[ObservableProperty] private bool _payAll = true;
	[ObservableProperty] private bool _payPaid;
	[ObservableProperty] private bool _payUnpaid;

	partial void OnPayAllChanged(bool value) { if (value) FilterChanged(); }
	partial void OnPayPaidChanged(bool value) { if (value) FilterChanged(); }
	partial void OnPayUnpaidChanged(bool value) { if (value) FilterChanged(); }

	// 5) بازه‌ی زمانی (تاریخ شمسی، مثل 1405/09/08)
	[ObservableProperty] private string _fromDateText = string.Empty;
	[ObservableProperty] private string _toDateText = string.Empty;

	[ObservableProperty]
	[NotifyPropertyChangedFor(nameof(HasDateError))]
	private string? _dateError;

	public bool HasDateError => !string.IsNullOrEmpty(DateError);

	partial void OnFromDateTextChanged(string value) => FilterChanged();
	partial void OnToDateTextChanged(string value) => FilterChanged();

	public bool HasDateFilter =>
		!string.IsNullOrWhiteSpace(FromDateText) || !string.IsNullOrWhiteSpace(ToDateText);

	/// <summary>true اگر هر فیلتری (غیر از پیش‌فرض) فعال باشد؛ دکمه‌ی «پاک‌کردن فیلترها» با آن دیده می‌شود.</summary>
	public bool HasActiveFilters =>
		HasSearchText || HasPlateFilter || HasDateFilter || !PayAll || !FilterAll;

	private void FilterChanged()
	{
		OnPropertyChanged(nameof(HasActiveFilters));
		OnPropertyChanged(nameof(HasPlateFilter));
		OnPropertyChanged(nameof(HasDateFilter));

		if (!_isResetting)
			_ = ReloadAsync(350);
	}

	// ───────────────────────── آمار چیپ‌ها ─────────────────────────

	[ObservableProperty] private int _allCount;
	[ObservableProperty] private int _openCount;
	[ObservableProperty] private int _completedCount;
	[ObservableProperty] private int _cancelledCount;

	// ───────────────────────── وضعیت نمایش ─────────────────────────

	[ObservableProperty] private bool _isLoading;
	[ObservableProperty][NotifyPropertyChangedFor(nameof(HasError))] private string? _error;
	[ObservableProperty] private bool _hasItems;
	[ObservableProperty] private string _resultText = string.Empty;

	public bool HasError => !string.IsNullOrWhiteSpace(Error);

	public string EmptyText => HasActiveFilters
		? "نتیجه‌ای با این فیلترها پیدا نشد."
		: "در این بخش توزینی ثبت نشده است.";

	// ───────────────────────── دستورها ─────────────────────────

	public async Task LoadAsync()
	{
		await ReloadAsync(0);
		_ = SyncThenReloadAsync();
	}

	[RelayCommand]
	private async Task Refresh()
	{
		await ReloadAsync(0);
		_ = SyncThenReloadAsync();
	}

	/// <summary>لیست اول از دیتابیس محلی می‌آید (فوری)؛ بعد در پس‌زمینه از سرور تازه می‌شود و اگر چیزی عوض شد دوباره بارگذاری می‌شود.</summary>
	private async Task SyncThenReloadAsync()
	{
		var changed = await _sync.SyncWeighingsQuietlyAsync();
		if (changed > 0 && !_isClosed)
			await ReloadAsync(0);
	}

	[RelayCommand]
	private void ClearSearch() => SearchText = string.Empty;

	[RelayCommand]
	private void ClearPlate()
	{
		_isResetting = true;
		try
		{
			PlateP1 = string.Empty;
			PlateP2 = string.Empty;
			PlateP3 = string.Empty;
			PlateP4 = string.Empty;
		}
		finally { _isResetting = false; }

		FilterChanged();
	}

	/// <summary>ویرایش توزین موقت (فقط برای رکوردهای باز).</summary>
	[RelayCommand]
	private void Edit(WeighingListItem? item)
	{
		if (item is null || !item.IsOpen)
			return;

		var changed = _windows.ShowDialog<WeighingEditViewModel>(vm => vm.Configure(item.Weighing));

		if (changed == true)
			_ = ReloadAsync(0);
	}

	[RelayCommand]
	private void ClearFilters()
	{
		_isResetting = true;
		try
		{
			SearchText = string.Empty;
			PlateP1 = PlateP2 = PlateP3 = PlateP4 = string.Empty;
			FromDateText = ToDateText = string.Empty;

			PayPaid = false;
			PayUnpaid = false;
			PayAll = true;

			FilterOpen = false;
			FilterCompleted = false;
			FilterCancelled = false;
			FilterAll = true;
		}
		finally { _isResetting = false; }

		FilterChanged();
		_ = ReloadAsync(0);
	}

	/// <summary>بازه‌ی سریع: today / week / month / all.</summary>
	[RelayCommand]
	private void SetRange(string? kind)
	{
		var today = DateTime.Now.Date;
		string from = string.Empty, to = string.Empty;

		switch (kind)
		{
			case "today":
				from = to = PersianDateHelper.FormatDate(today);
				break;
			case "week":
				from = PersianDateHelper.FormatDate(today.AddDays(-6));
				to = PersianDateHelper.FormatDate(today);
				break;
			case "month":
				var first = Persian.ToDateTime(Persian.GetYear(today), Persian.GetMonth(today), 1, 0, 0, 0, 0);
				from = PersianDateHelper.FormatDate(first);
				to = PersianDateHelper.FormatDate(today);
				break;
		}

		_isResetting = true;
		try
		{
			FromDateText = from;
			ToDateText = to;
		}
		finally { _isResetting = false; }

		FilterChanged();
		_ = ReloadAsync(0);
	}

	/// <summary>باز کردن گزارش کامل یک توزین در دیالوگ جدا.</summary>
	[RelayCommand]
	private void ShowDetails(WeighingListItem? item)
	{
		if (item is null)
			return;

		var changed = _windows.ShowDialog<WeighingDetailsViewModel>(vm => vm.Configure(item));

		// توزین موقت نهایی یا لغو شد ← لیست و شمارنده‌ها تازه شوند
		if (changed == true)
			_ = ReloadAsync(0);
	}

	/// <summary>فعلاً فقط جایگاه دکمه است؛ منطق چاپ بعداً همین‌جا اضافه می‌شود.</summary>
	[RelayCommand]
	private async Task Print(WeighingListItem? item)
	{
		if (item is null)
			return;

		try
		{
			await _print.PrintAsync(item.Weighing);
		}
		catch (Exception ex)
		{
			_windows.ShowMessage($"چاپ انجام نشد: {ex.Message}", "خطا", DialogKind.Error);
		}
	}

	// ───────────────────────── بارگذاری ─────────────────────────

	private WeighingStatus[] CurrentStatuses() =>
		FilterOpen ? new[] { WeighingStatus.Open }
		: FilterCompleted ? new[] { WeighingStatus.Completed }
		: FilterCancelled ? new[] { WeighingStatus.Cancelled }
		: new[] { WeighingStatus.Open, WeighingStatus.Completed }; // «همه» = موقت + نهایی

	private WeighingSearchQuery BuildQuery()
	{
		string? dateError = null;
		DateTime? from = null, toExclusive = null;

		if (!string.IsNullOrWhiteSpace(FromDateText))
		{
			if (TryParsePersianDate(FromDateText, out var f)) from = f;
			else dateError = "تاریخ نامعتبر است (مثال: 1405/09/08).";
		}

		if (!string.IsNullOrWhiteSpace(ToDateText))
		{
			if (TryParsePersianDate(ToDateText, out var t)) toExclusive = t.AddDays(1);
			else dateError = "تاریخ نامعتبر است (مثال: 1405/09/08).";
		}

		if (from is { } a && toExclusive is { } b && a >= b)
		{
			dateError = "تاریخ شروع باید قبل از تاریخ پایان باشد.";
			from = null;
			toExclusive = null;
		}

		DateError = dateError;

		return new WeighingSearchQuery
		{
			Text = NormalizeQuery(SearchText),
			Statuses = CurrentStatuses(),
			From = from,
			ToExclusive = toExclusive,
			PlateP1 = NullIfEmpty(PlateP1),
			PlateP2 = NullIfEmpty(PlateP2),
			PlateP3 = NullIfEmpty(PlateP3),
			PlateP4 = NullIfEmpty(PlateP4),
			Payment = PayPaid ? PaymentState.Paid : PayUnpaid ? PaymentState.Unpaid : null,
			Take = PageSize
		};
	}

	/// <summary>با تأخیر کوتاه (debounce) اجرا می‌شود؛ درخواست جدید، درخواست قبلی را لغو می‌کند.</summary>
	private async Task ReloadAsync(int delayMs)
	{
		_reloadCts?.Cancel();
		var cts = new CancellationTokenSource();
		_reloadCts = cts;

		try
		{
			if (delayMs > 0)
				await Task.Delay(delayMs, cts.Token);

			IsLoading = true;
			Error = null;

			// بعد از تأخیر ساخته می‌شود تا تغییر هم‌زمان چند RadioButton همه اعمال شده باشد
			var query = BuildQuery();

			var list = await _weighings.SearchAsync(query);
			var counts = await _weighings.GetCountsAsync(query);

			if (cts.IsCancellationRequested || _isClosed)
				return;

			Items.Clear();
			foreach (var w in list)
				Items.Add(new WeighingListItem(w));

			OpenCount = counts.Open;
			CompletedCount = counts.Completed;
			CancelledCount = counts.Cancelled;
			AllCount = counts.Open + counts.Completed;

			HasItems = Items.Count > 0;
			ResultText = list.Count >= PageSize
				? $"{PageSize} مورد اول نمایش داده شد؛ برای نتیجه‌ی دقیق‌تر فیلترها را کامل‌تر کنید."
				: $"{list.Count} توزین";
			OnPropertyChanged(nameof(EmptyText));
		}
		catch (OperationCanceledException)
		{
			// درخواست جدیدتری جایگزین شده است
		}
		catch (Exception ex)
		{
			if (!cts.IsCancellationRequested && !_isClosed)
				Error = $"دریافت اطلاعات ناموفق بود: {ex.Message}";
		}
		finally
		{
			if (ReferenceEquals(_reloadCts, cts))
				IsLoading = false;
		}
	}

	// ───────────────────────── ابزارها ─────────────────────────

	private static string? NullIfEmpty(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();

	/// <summary>ارقام فارسی/عربی ← انگلیسی، «ي» و «ك» عربی ← فارسی، فاصله‌های اضافه حذف.</summary>
	private static string NormalizeQuery(string? text)
	{
		if (string.IsNullOrWhiteSpace(text))
			return string.Empty;

		var sb = new StringBuilder(text.Length);
		foreach (var c in text)
		{
			if (c is >= '\u06F0' and <= '\u06F9')
				sb.Append((char)('0' + (c - '\u06F0')));
			else if (c is >= '\u0660' and <= '\u0669')
				sb.Append((char)('0' + (c - '\u0660')));
			else if (c == 'ي')
				sb.Append('ی');
			else if (c == 'ك')
				sb.Append('ک');
			else
				sb.Append(c);
		}

		return sb.ToString().Trim();
	}

	/// <summary>«1405/09/08» یا «1405-9-8» یا «14050908» ← تاریخ میلادی (شروع آن روز).</summary>
	private static bool TryParsePersianDate(string? text, out DateTime date)
	{
		date = default;

		var t = NormalizeQuery(text);
		if (t.Length == 0)
			return false;

		var parts = t.Split(new[] { '/', '-', '.' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

		int y, m, d;
		if (parts.Length == 3 &&
			int.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out y) &&
			int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out m) &&
			int.TryParse(parts[2], NumberStyles.None, CultureInfo.InvariantCulture, out d))
		{
		}
		else if (parts.Length == 1 && parts[0].Length == 8 &&
			int.TryParse(parts[0][..4], NumberStyles.None, CultureInfo.InvariantCulture, out y) &&
			int.TryParse(parts[0][4..6], NumberStyles.None, CultureInfo.InvariantCulture, out m) &&
			int.TryParse(parts[0][6..], NumberStyles.None, CultureInfo.InvariantCulture, out d))
		{
		}
		else
		{
			return false;
		}

		try
		{
			date = Persian.ToDateTime(y, m, d, 0, 0, 0, 0);
			return true;
		}
		catch (ArgumentOutOfRangeException)
		{
			return false;
		}
	}

	/// <summary>هنگام بسته‌شدن پنجره صدا زده می‌شود.</summary>
	public void Shutdown()
	{
		_isClosed = true;
		_reloadCts?.Cancel();
	}
}