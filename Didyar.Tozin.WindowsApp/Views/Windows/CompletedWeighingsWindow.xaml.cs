using Didyar.Tozin.WindowsApp.ViewModels;
using Didyar.Tozin.WindowsApp.Views.Controls;
using MahApps.Metro.IconPacks;
using System;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;

namespace Didyar.Tozin.WindowsApp.Views.Windows;

public partial class CompletedWeighingsWindow : Window
{
	// اندازه طراحی (همان اندازه‌ای که XAML برایش نوشته شده)
	private const double DesignWidth = 1380;
	private const double DesignHeight = 860;

	private const double RestoreWidthRatio = 0.80;
	private const double RestoreHeightLimit = 0.92;

	private const double MinScale = 0.75;
	private const double MaxScale = 1.15;

	private readonly CompletedWeighingsViewModel _viewModel;
	private readonly Effect? _rootShadow;
	private readonly Thickness _rootMargin;
	private readonly CornerRadius _rootCorner;

	public CompletedWeighingsWindow(CompletedWeighingsViewModel viewModel)
	{
		InitializeComponent();

		_viewModel = viewModel;
		DataContext = viewModel;

		_rootShadow = RootBorder.Effect;
		_rootMargin = RootBorder.Margin;
		_rootCorner = RootBorder.CornerRadius;

		ApplyScreenLimits();

		Loaded += async (_, _) =>
		{
			SearchBox.Focus();
			await _viewModel.LoadAsync();
		};

		SizeChanged += (_, _) => UpdateScale();
		StateChanged += (_, _) =>
		{
			UpdateMaximizeIcon();
			UpdateChromeForState();
		};

		// پنجره در حالت عادی (نه تمام‌صفحه) باز می‌شود
		UpdateMaximizeIcon();
		UpdateChromeForState();
	}

	private void ApplyScreenLimits()
	{
		Rect area = SystemParameters.WorkArea;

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

	private void UpdateScale()
	{
		if (ActualWidth <= 0 || ActualHeight <= 0)
			return;

		double scale = Math.Min(ActualWidth / DesignWidth, ActualHeight / DesignHeight);
		scale = Math.Max(MinScale, Math.Min(MaxScale, scale));

		RootScale.ScaleX = scale;
		RootScale.ScaleY = scale;
	}

	private void UpdateChromeForState()
	{
		bool max = WindowState == WindowState.Maximized;

		RootBorder.Margin = max ? new Thickness(0) : _rootMargin;
		RootBorder.CornerRadius = max ? new CornerRadius(0) : _rootCorner;
		RootBorder.Effect = max ? null : _rootShadow;

		TitleBar.CornerRadius = max ? new CornerRadius(0) : new CornerRadius(12, 12, 0, 0);
	}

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

	/// <summary>کلیک روی هر نقطه‌ی ردیف (به‌جز دکمه‌ها) دیالوگ جزئیات را باز می‌کند.</summary>
	private void Row_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		if (IsInsideButton(e.OriginalSource as DependencyObject))
			return;

		if (((FrameworkElement)sender).DataContext is WeighingListItem item)
			_viewModel.ShowDetailsCommand.Execute(item);
	}

	private static bool IsInsideButton(DependencyObject? d)
	{
		while (d is not null)
		{
			if (d is ButtonBase)
				return true;

			d = d is Visual or System.Windows.Media.Media3D.Visual3D
				? VisualTreeHelper.GetParent(d)
				: LogicalTreeHelper.GetParent(d);
		}

		return false;
	}

	/// <summary>Esc: اول جستجو را پاک می‌کند، بار دوم پنجره را می‌بندد. Ctrl+F: رفتن به کادر جستجو.</summary>
	protected override void OnPreviewKeyDown(KeyEventArgs e)
	{
		base.OnPreviewKeyDown(e);

		if (e.Key == Key.Escape)
		{
			if (Keyboard.FocusedElement is DependencyObject focused &&
				FindDatePicker(focused) is { IsDropDownOpen: true } picker)
			{
				picker.CloseDropDown();
				e.Handled = true;
				return;
			}

			if (_viewModel.HasSearchText)
				_viewModel.SearchText = string.Empty;
			else
				DialogResult = false;

			e.Handled = true;
		}
		else if (e.Key == Key.F && Keyboard.Modifiers == ModifierKeys.Control)
		{
			SearchBox.Focus();
			SearchBox.SelectAll();
			e.Handled = true;
		}
	}

	private static PersianDatePicker? FindDatePicker(DependencyObject? d)
	{
		while (d is not null)
		{
			if (d is PersianDatePicker picker)
				return picker;

			d = d is Visual or System.Windows.Media.Media3D.Visual3D
				? VisualTreeHelper.GetParent(d)
				: LogicalTreeHelper.GetParent(d);
		}

		return null;
	}

	protected override void OnClosed(EventArgs e)
	{
		_viewModel.Shutdown();
		base.OnClosed(e);
	}
}