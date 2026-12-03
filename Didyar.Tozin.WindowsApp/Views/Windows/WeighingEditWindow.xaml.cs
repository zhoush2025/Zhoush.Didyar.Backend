using Didyar.Tozin.WindowsApp.ViewModels;
using System.Windows;
using System.Windows.Input;

namespace Didyar.Tozin.WindowsApp.Views.Windows;

public partial class WeighingEditWindow : Window
{
	public WeighingEditWindow(WeighingEditViewModel viewModel)
	{
		InitializeComponent();
		DialogScale.Apply(this, RootScale);

		DataContext = viewModel;
		viewModel.CloseRequested += ok => DialogResult = ok;

		MaxHeight = SystemParameters.WorkArea.Height * 0.95;
	}

	private void Header_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (e.ButtonState == MouseButtonState.Pressed)
			DragMove();
	}

	private void CancelButton_Click(object sender, RoutedEventArgs e) => DialogResult = false;
}