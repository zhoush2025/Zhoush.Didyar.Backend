using Didyar.Tozin.WindowsApp.ViewModels;
using MahApps.Metro.IconPacks;
using System;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Effects;
using System.Windows.Threading;

namespace Didyar.Tozin.WindowsApp.Views.Windows;

public partial class RegisterWeighingWindow : Window
{
	// ===== اندازه طراحی (همان اندازه‌ای که XAML برایش نوشته شده) =====
	private const double DesignWidth = 1380;
	private const double DesignHeight = 860;

	// ===== اندازه‌ی حالت عادی (بعد از Restore) نسبت به مانیتور =====
	private const double RestoreWidthRatio = 0.80;
	private const double RestoreHeightLimit = 0.90;

	// محدوده مقیاس محتوا (حالت تمام‌صفحه روی مانیتور بزرگ هم زیادی درشت نشود)
	private const double MinScale = 0.75;
	private const double MaxScale = 1.15;

	private readonly RegisterWeighingViewModel _viewModel;
	private readonly Effect? _rootShadow;
	private readonly Thickness _rootMargin;
	private readonly CornerRadius _rootCorner;

	public RegisterWeighingWindow(RegisterWeighingViewModel viewModel)
	{
		InitializeComponent();

		_viewModel = viewModel;
		DataContext = viewModel;

		_viewModel.CaptureSnapshot = () => CameraPlayer.CaptureJpegBase64();

		// مقادیر حالت عادی را برای بازگرداندن بعد از Maximize نگه می‌داریم
		_rootShadow = RootBorder.Effect;
		_rootMargin = RootBorder.Margin;
		_rootCorner = RootBorder.CornerRadius;

		ApplyScreenLimits();

		// دریافت ایستگاه‌ها و نوع بار بعد از نمایش پنجره
		Loaded += async (_, _) => await _viewModel.LoadDataAsync();

		// با فعال‌شدن حالت دستی، فوکوس مستقیم روی کادر وزن می‌رود
		_viewModel.PropertyChanged += (_, e) =>
		{
			if (e.PropertyName == nameof(RegisterWeighingViewModel.IsEditingManualWeight) && _viewModel.IsEditingManualWeight)
			{
				Dispatcher.BeginInvoke(DispatcherPriority.Input, new Action(() =>
				{
					ManualWeightBox.Focus();
					ManualWeightBox.SelectAll();
				}));
			}
		};

		SizeChanged += (_, _) => UpdateScale();
		StateChanged += (_, _) =>
		{
			UpdateMaximizeIcon();
			UpdateChromeForState();
		};

		// فرم به‌صورت تمام‌صفحه باز می‌شود؛ آیکن دکمه باید «بازگردانی» باشد
		UpdateMaximizeIcon();
		UpdateChromeForState();
	}

	/// <summary>اندازه‌ی حالت عادی نسبت به مانیتور + جلوگیری از پوشاندن نوار وظیفه در Maximize.</summary>
	private void ApplyScreenLimits()
	{
		Rect area = SystemParameters.WorkArea;   // DIP؛ اسکیل ویندوز خودکار لحاظ می‌شود

		MaxWidth = area.Width;
		MaxHeight = area.Height;

		double width = Math.Max(MinWidth, Math.Min(DesignWidth, area.Width * RestoreWidthRatio));
		double height = width * DesignHeight / DesignWidth;

		double maxHeight = area.Height * RestoreHeightLimit;
		if (height > maxHeight)
		{
			height = maxHeight;
			width = Math.Max(MinWidth, height * DesignWidth / DesignHeight);
		}

		Width = width;
		Height = Math.Max(MinHeight, height);
	}

	/// <summary>مقیاس فونت‌ها، آیکون‌ها و فاصله‌ها بر اساس اندازه‌ی پنجره؛ چیدمان همچنان کل پنجره را پر می‌کند.</summary>
	private void UpdateScale()
	{
		if (ActualWidth <= 0 || ActualHeight <= 0)
			return;

		double scale = Math.Min(ActualWidth / DesignWidth, ActualHeight / DesignHeight);
		scale = Math.Max(MinScale, Math.Min(MaxScale, scale));

		RootScale.ScaleX = scale;
		RootScale.ScaleY = scale;
	}

	/// <summary>در حالت Maximize حاشیه، سایه و گوشه‌های گرد حذف می‌شوند.</summary>
	private void UpdateChromeForState()
	{
		bool max = WindowState == WindowState.Maximized;

		RootBorder.Margin = max ? new Thickness(0) : _rootMargin;
		RootBorder.CornerRadius = max ? new CornerRadius(0) : _rootCorner;
		RootBorder.Effect = max ? null : _rootShadow;

		TitleBar.CornerRadius = max ? new CornerRadius(0) : new CornerRadius(12, 12, 0, 0);
		FooterBar.CornerRadius = max ? new CornerRadius(0) : new CornerRadius(0, 0, 12, 12);
	}

	/// <summary>کشیدن نوار عنوان = جابجایی پنجره؛ دابل‌کلیک = بزرگ/کوچک‌کردن.</summary>
	private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (e.ClickCount == 2)
		{
			MaximizeButton_Click(sender, e);
			return;
		}

		if (e.ButtonState == MouseButtonState.Pressed && WindowState == WindowState.Normal)
			DragMove();
	}

	private void CloseButton_Click(object sender, RoutedEventArgs e) => DialogResult = false;

	private void MaximizeButton_Click(object sender, RoutedEventArgs e)
		=> WindowState = WindowState == WindowState.Maximized
			? WindowState.Normal
			: WindowState.Maximized;

	private void UpdateMaximizeIcon()
	{
		MaximizeIcon.Kind = WindowState == WindowState.Maximized
			? PackIconMaterialKind.WindowRestore
			: PackIconMaterialKind.WindowMaximize;
	}

	// ───────────── ورودی وزن دستی ─────────────

	/// <summary>فقط رقم (فارسی/عربی/انگلیسی) و نقطه‌ی اعشار پذیرفته می‌شود.</summary>
	private static string FilterWeightChars(string? text)
	{
		if (string.IsNullOrEmpty(text))
			return string.Empty;

		var sb = new StringBuilder(text.Length);
		foreach (var c in text)
		{
			if (c is >= '0' and <= '9')
				sb.Append(c);
			else if (c is >= '\u06F0' and <= '\u06F9')
				sb.Append((char)('0' + (c - '\u06F0')));
			else if (c is >= '\u0660' and <= '\u0669')
				sb.Append((char)('0' + (c - '\u0660')));
			else if (c is '.' or '\u066B' or '/' or ',')
				sb.Append('.');
		}
		return sb.ToString();
	}

	private static void InsertWeightText(TextBox tb, string incoming)
	{
		var filtered = FilterWeightChars(incoming);
		if (filtered.Length == 0)
			return;

		var start = tb.SelectionStart;
		var text = tb.Text.Remove(start, tb.SelectionLength).Insert(start, filtered);

		// بیش از یک نقطه‌ی اعشار یا طول زیاد مجاز نیست
		if (text.Length > tb.MaxLength || text.IndexOf('.') != text.LastIndexOf('.'))
			return;

		tb.Text = text;
		tb.CaretIndex = start + filtered.Length;
	}

	private void ManualWeight_PreviewTextInput(object sender, TextCompositionEventArgs e)
	{
		e.Handled = true;
		InsertWeightText((TextBox)sender, e.Text);
	}

	private void ManualWeight_Pasting(object sender, DataObjectPastingEventArgs e)
	{
		e.CancelCommand();

		if (e.DataObject.GetData(DataFormats.UnicodeText) is string pasted)
			InsertWeightText((TextBox)sender, pasted.Trim());
	}

	private void ManualWeight_PreviewKeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Space)
			e.Handled = true;
	}

	protected override void OnClosed(EventArgs e)
	{
		_viewModel.Shutdown();
		base.OnClosed(e);
	}

	private void CameraHost_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		var url = _viewModel.CameraUrl;
		if (string.IsNullOrWhiteSpace(url))
			return;   // دوربینی تعریف نشده

		// پخش پنجره‌ی اصلی را موقتاً متوقف می‌کنیم تا دو اتصال هم‌زمان به دوربین نباشد
		CameraPlayer.Source = null;

		var window = new CameraFullScreenWindow(url, _viewModel.CameraTitle, _viewModel.CameraStatusText)
		{
			Owner = this
		};
		window.ShowDialog();

		// برگرداندن پخش (دوباره وصل می‌شود)
		CameraPlayer.SetBinding(
			Views.Controls.RtspPlayerControl.SourceProperty,
			new System.Windows.Data.Binding(nameof(RegisterWeighingViewModel.CameraUrl)));
	}
}