using Didyar.Tozin.WindowsApp.ViewModels;
using System.Windows;
using System.Windows.Input;

namespace Didyar.Tozin.WindowsApp.Views.Windows;

public partial class PrintSettingsWindow : Window
{
	public PrintSettingsWindow(PrintSettingsViewModel viewModel)
	{
		InitializeComponent();
		DialogScale.Apply(this, RootScale);

		DataContext = viewModel;

		viewModel.CloseRequested += ok => DialogResult = ok;
	}

	private void Header_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (e.ButtonState == MouseButtonState.Pressed)
			DragMove();
	}

	private void CancelButton_Click(object sender, RoutedEventArgs e) => DialogResult = false;
}