using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Didyar.Tozin.WindowsApp.Views.Controls;

/// <summary>
/// انتخاب تاریخ شمسی. مقدار به‌صورت متن «1405/09/08» در <see cref="Text"/> نگه داشته می‌شود
/// (هم تایپ دستی ممکن است، هم انتخاب از تقویم).
/// </summary>
public partial class PersianDatePicker : UserControl
{
	private static readonly PersianCalendar Pc = new();

	private static readonly string[] MonthNames =
	{
		"فروردین", "اردیبهشت", "خرداد", "تیر", "مرداد", "شهریور",
		"مهر", "آبان", "آذر", "دی", "بهمن", "اسفند"
	};

	private int _viewYear;
	private int _viewMonth;
	private DateTime _closedAt = DateTime.MinValue;

	public PersianDatePicker()
	{
		InitializeComponent();
	}

	public static readonly DependencyProperty TextProperty = DependencyProperty.Register(
		nameof(Text), typeof(string), typeof(PersianDatePicker),
		new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

	public string Text
	{
		get => (string)GetValue(TextProperty);
		set => SetValue(TextProperty, value ?? string.Empty);
	}

	public static readonly DependencyProperty PlaceholderProperty = DependencyProperty.Register(
		nameof(Placeholder), typeof(string), typeof(PersianDatePicker), new PropertyMetadata(string.Empty));

	public string Placeholder
	{
		get => (string)GetValue(PlaceholderProperty);
		set => SetValue(PlaceholderProperty, value);
	}

	public bool IsDropDownOpen => CalendarPopup.IsOpen;

	public void CloseDropDown() => CalendarPopup.IsOpen = false;

	// ───────────── باز و بسته‌شدن ─────────────

	private void OpenButton_Click(object sender, RoutedEventArgs e)
	{
		// کلیک روی همین دکمه وقتی تقویم باز است، اول آن را می‌بندد؛ نباید دوباره باز شود
		if ((DateTime.UtcNow - _closedAt).TotalMilliseconds < 250)
			return;

		if (TryParse(Text, out var y, out var m, out _))
		{
			_viewYear = y;
			_viewMonth = m;
		}
		else
		{
			var now = DateTime.Now;
			_viewYear = Pc.GetYear(now);
			_viewMonth = Pc.GetMonth(now);
		}

		BuildDays();
		CalendarPopup.IsOpen = true;
	}

	private void CalendarPopup_Closed(object? sender, EventArgs e) => _closedAt = DateTime.UtcNow;

	// ───────────── ناوبری ─────────────

	private void PrevMonth_Click(object sender, RoutedEventArgs e) => MoveMonth(-1);
	private void NextMonth_Click(object sender, RoutedEventArgs e) => MoveMonth(1);
	private void PrevYear_Click(object sender, RoutedEventArgs e) => MoveMonth(-12);
	private void NextYear_Click(object sender, RoutedEventArgs e) => MoveMonth(12);

	private void MoveMonth(int delta)
	{
		var index = _viewYear * 12 + (_viewMonth - 1) + delta;
		index = Math.Clamp(index, 1 * 12, 9000 * 12 + 11);

		_viewYear = index / 12;
		_viewMonth = index % 12 + 1;
		BuildDays();
	}

	private void Today_Click(object sender, RoutedEventArgs e)
	{
		var now = DateTime.Now;
		Text = Format(Pc.GetYear(now), Pc.GetMonth(now), Pc.GetDayOfMonth(now));
		CloseDropDown();
	}

	private void Clear_Click(object sender, RoutedEventArgs e)
	{
		Text = string.Empty;
		CloseDropDown();
	}

	// ───────────── ساخت روزهای ماه ─────────────

	private void BuildDays()
	{
		DaysGrid.Children.Clear();
		TitleText.Text = $"{MonthNames[_viewMonth - 1]} {_viewYear}";

		var first = Pc.ToDateTime(_viewYear, _viewMonth, 1, 0, 0, 0, 0);
		var offset = ((int)first.DayOfWeek + 1) % 7;   // شنبه = ۰
		var daysInMonth = Pc.GetDaysInMonth(_viewYear, _viewMonth);

		var hasSelected = TryParse(Text, out var sy, out var sm, out var sd);
		var now = DateTime.Now;
		int ty = Pc.GetYear(now), tm = Pc.GetMonth(now), td = Pc.GetDayOfMonth(now);

		var dark = (Brush)FindResource("BrushDark");
		var amber = (Brush)FindResource("BrushAmber");
		var style = (Style)FindResource("Cal.Day");

		for (var i = 0; i < offset; i++)
			DaysGrid.Children.Add(new Border());

		for (var day = 1; day <= daysInMonth; day++)
		{
			var button = new Button
			{
				Content = day.ToString(CultureInfo.InvariantCulture),
				Style = style,
				Tag = day
			};

			if (hasSelected && sy == _viewYear && sm == _viewMonth && sd == day)
			{
				button.Background = dark;
				button.Foreground = amber;
			}
			else if (ty == _viewYear && tm == _viewMonth && td == day)
			{
				button.BorderBrush = amber;
			}

			button.Click += Day_Click;
			DaysGrid.Children.Add(button);
		}
	}

	private void Day_Click(object sender, RoutedEventArgs e)
	{
		if (sender is not Button { Tag: int day })
			return;

		Text = Format(_viewYear, _viewMonth, day);
		CloseDropDown();
	}

	// ───────────── ابزارها ─────────────

	private static string Format(int y, int m, int d) => $"{y:0000}/{m:00}/{d:00}";

	/// <summary>«1405/09/08» یا «1405-9-8» (ارقام فارسی هم قبول است).</summary>
	private static bool TryParse(string? text, out int y, out int m, out int d)
	{
		y = m = d = 0;
		if (string.IsNullOrWhiteSpace(text))
			return false;

		var chars = text.Select(c =>
			c is >= '\u06F0' and <= '\u06F9' ? (char)('0' + (c - '\u06F0'))
			: c is >= '\u0660' and <= '\u0669' ? (char)('0' + (c - '\u0660'))
			: c).ToArray();

		var parts = new string(chars).Split(new[] { '/', '-', '.' },
			StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

		if (parts.Length != 3 ||
			!int.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out y) ||
			!int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out m) ||
			!int.TryParse(parts[2], NumberStyles.None, CultureInfo.InvariantCulture, out d))
			return false;

		if (y < 1 || y > 9000 || m < 1 || m > 12)
			return false;

		return d >= 1 && d <= Pc.GetDaysInMonth(y, m);
	}

	private void Input_GotKeyboardFocus(object sender, System.Windows.Input.KeyboardFocusChangedEventArgs e)
	{
		Frame.BorderBrush = (Brush)FindResource("BrushAmber");
		Frame.Background = Brushes.White;
	}

	private void Input_LostKeyboardFocus(object sender, System.Windows.Input.KeyboardFocusChangedEventArgs e)
	{
		Frame.BorderBrush = (Brush)FindResource("BrushBorder");
		Frame.Background = (Brush)new BrushConverter().ConvertFromString("#F7F9FC")!;
	}
}