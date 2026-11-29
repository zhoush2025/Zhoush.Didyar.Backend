using Didyar.Tozin.WindowsApp.ViewModels;
using MahApps.Metro.IconPacks;
using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Effects;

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

		// مقادیر حالت عادی را برای بازگرداندن بعد از Maximize نگه می‌داریم
		_rootShadow = RootBorder.Effect;
		_rootMargin = RootBorder.Margin;
		_rootCorner = RootBorder.CornerRadius;

		ApplyScreenLimits();

		// دریافت ایستگاه‌ها و نوع بار بعد از نمایش پنجره
		Loaded += async (_, _) => await _viewModel.LoadDataAsync();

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

	protected override void OnClosed(EventArgs e)
	{
		_viewModel.Shutdown();
		base.OnClosed(e);
	}
}