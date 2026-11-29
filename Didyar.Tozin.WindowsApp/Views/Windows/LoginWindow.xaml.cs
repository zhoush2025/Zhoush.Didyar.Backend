using Didyar.Tozin.WindowsApp.ViewModels;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Didyar.Tozin.WindowsApp.Views.Windows;

/// <summary>
/// Interaction logic for LoginWindow.xaml
/// </summary>
public partial class LoginWindow : Window
{
	private readonly LoginViewModel _viewModel;

	// اندازه طراحی اصلی فرم (همان که در XAML داخل Viewbox است)
	private const double DesignWidth = 1100;
	private const double DesignHeight = 680;

	// تنظیمات اندازه نسبت به مانیتور
	private const double ScreenWidthRatio = 0.50;   // 50% عرض فضای قابل‌استفاده؛ برای کوچک‌تر: 0.45
	private const double ScreenHeightLimit = 0.80;  // حداکثر 80% ارتفاع
	private const double MinWindowWidth = 760;
	private const double MaxWindowWidth = 1100;

	public LoginWindow(LoginViewModel viewModel)
	{
		InitializeComponent();
		ApplyResponsiveSize();

		_viewModel = viewModel;
		DataContext = viewModel;

		_viewModel.LoginSucceeded += () => DialogResult = true;
	}

	private void ApplyResponsiveSize()
	{
		// WorkArea بر حسب DIP است، پس اسکیل ویندوز (125%، 150% و ...) خودکار لحاظ می‌شود
		Rect area = SystemParameters.WorkArea;

		double width = Math.Max(MinWindowWidth, Math.Min(MaxWindowWidth, area.Width * ScreenWidthRatio));
		double height = width * DesignHeight / DesignWidth;

		double maxHeight = area.Height * ScreenHeightLimit;
		if (height > maxHeight)
		{
			height = maxHeight;
			width = height * DesignWidth / DesignHeight;
		}

		Width = width;
		Height = height;
	}

	// جابه‌جایی پنجره با کشیدن (چون WindowStyle=None است)
	private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (e.ButtonState == MouseButtonState.Pressed)
		{
			try { DragMove(); } catch (InvalidOperationException) { }
		}
	}

	private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
	{
		_viewModel.Password = PasswordBox.Password;
	}

	private void CloseButton_Click(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void ShowPasswordToggle_Checked(
	object sender, RoutedEventArgs e)
	{
		VisiblePasswordBox.Text = PasswordBox.Password;

		PasswordBox.Visibility = Visibility.Collapsed;
		VisiblePasswordBox.Visibility = Visibility.Visible;

		VisiblePasswordBox.Focus();
		VisiblePasswordBox.CaretIndex = VisiblePasswordBox.Text.Length;
	}

	private void ShowPasswordToggle_Unchecked(
		object sender, RoutedEventArgs e)
	{
		PasswordBox.Password = VisiblePasswordBox.Text;

		VisiblePasswordBox.Visibility = Visibility.Collapsed;
		PasswordBox.Visibility = Visibility.Visible;

		PasswordBox.Focus();
	}

	private void VisiblePasswordBox_TextChanged(
		object sender, TextChangedEventArgs e)
	{
		if (ShowPasswordToggle.IsChecked == true)
		{
			PasswordBox.Password = VisiblePasswordBox.Text;
		}
	}
}
