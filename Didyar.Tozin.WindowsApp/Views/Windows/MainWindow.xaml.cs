using Didyar.Tozin.WindowsApp.ViewModels;
using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Effects;

namespace Didyar.Tozin.WindowsApp.Views.Windows;

public partial class MainWindow : Window
{
	// ===== اندازه طراحی (همان اندازه‌ای که XAML برایش نوشته شده) =====
	private const double DesignWidth = 1380;
	private const double DesignHeight = 860;

	// ===== تنظیمات اندازه نسبت به مانیتور =====
	private const double ScreenWidthRatio = 0.68;   // درصد عرض فضای قابل‌استفاده؛ کوچک‌تر: 0.60
	private const double ScreenHeightLimit = 0.85;  // حداکثر درصد ارتفاع
	private const double MaxStartWidth = 1280;

	// محدوده مقیاس محتوا
	private const double MinScale = 0.65;
	private const double MaxScale = 1.6;

	private readonly MainViewModel _viewModel;
	private readonly Effect? _rootShadow;
	private readonly Thickness _rootMargin;
	private readonly CornerRadius _rootCorner;

	public MainWindow(MainViewModel viewModel)
	{
		InitializeComponent();

		_viewModel = viewModel;
		DataContext = viewModel;

		// مقادیر حالت عادی را برای بازگرداندن بعد از Maximize نگه می‌داریم
		_rootShadow = RootBorder.Effect;
		_rootMargin = RootBorder.Margin;
		_rootCorner = RootBorder.CornerRadius;

		ApplyInitialSize();

		// DialogResult = true یعنی «خروج از حساب» (App دوباره پنجره‌ی ورود را نشان می‌دهد)
		_viewModel.LogoutRequested += () => DialogResult = true;

		SizeChanged += (_, _) => UpdateScale();
		StateChanged += (_, _) =>
		{
			UpdateMaximizeIcon();
			UpdateChromeForState();
		};

		UpdateScale();
	}

	/// <summary>اندازه‌ی اولیه نسبت به فضای قابل‌استفاده مانیتور (DPI خودکار لحاظ می‌شود).</summary>
	private void ApplyInitialSize()
	{
		Rect area = SystemParameters.WorkArea;

		// جلوگیری از پوشاندن نوار وظیفه هنگام Maximize (چون WindowStyle=None است)
		MaxWidth = area.Width;
		MaxHeight = area.Height;

		double width = Math.Max(MinWidth, Math.Min(MaxStartWidth, area.Width * ScreenWidthRatio));
		double height = width * DesignHeight / DesignWidth;

		double maxHeight = area.Height * ScreenHeightLimit;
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

	private void MinimizeButton_Click(object sender, RoutedEventArgs e)
		=> WindowState = WindowState.Minimized;

	private void CloseButton_Click(object sender, RoutedEventArgs e)
		=> Close();

	private void MaximizeButton_Click(object sender, RoutedEventArgs e)
		=> WindowState = WindowState == WindowState.Maximized
			? WindowState.Normal
			: WindowState.Maximized;

	private void UpdateMaximizeIcon()
	{
		if (MaximizeIcon == null)
			return;

		MaximizeIcon.Kind = WindowState == WindowState.Maximized
			? MahApps.Metro.IconPacks.PackIconMaterialKind.WindowRestore
			: MahApps.Metro.IconPacks.PackIconMaterialKind.WindowMaximize;
	}

	protected override void OnClosed(EventArgs e)
	{
		_viewModel.StopClock();
		base.OnClosed(e);
	}
}