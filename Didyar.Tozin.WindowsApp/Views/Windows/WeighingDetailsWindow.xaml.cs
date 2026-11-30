using Didyar.Tozin.WindowsApp.ViewModels;
using System.Windows;
using System.Windows.Input;

namespace Didyar.Tozin.WindowsApp.Views.Windows;

public partial class WeighingDetailsWindow : Window
{
	public WeighingDetailsWindow(WeighingDetailsViewModel viewModel)
	{
		InitializeComponent();
		DialogScale.Apply(this, RootScale);

		DataContext = viewModel;

		// بعد از نهایی‌کردن/لغو موفق، DialogResult = true ← صفحه‌ی لیست دوباره بارگذاری می‌شود
		viewModel.CloseRequested += ok => DialogResult = ok;

		// وقتی رکورد زیاد است، پنجره از صفحه بیرون نزند؛ بدنه اسکرول می‌خورد
		MaxHeight = SystemParameters.WorkArea.Height * 0.95;
	}

	private void Header_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (e.ButtonState == MouseButtonState.Pressed)
			DragMove();
	}

	private void CloseButton_Click(object sender, RoutedEventArgs e) => Close();
}