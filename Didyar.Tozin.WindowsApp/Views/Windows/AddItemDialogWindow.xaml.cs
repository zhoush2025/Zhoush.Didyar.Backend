using Didyar.Tozin.WindowsApp.ViewModels;
using System.Windows;
using System.Windows.Input;

namespace Didyar.Tozin.WindowsApp.Views.Windows;

public partial class AddItemDialogWindow : Window
{
	public AddItemDialogWindow(AddItemDialogViewModel viewModel)
	{
		InitializeComponent();
		DialogScale.Apply(this, RootScale);

		DataContext = viewModel;

		// بعد از ثبت موفق، DialogResult = true و پنجره بسته می‌شود
		viewModel.CloseRequested += ok => DialogResult = ok;

		Loaded += (_, _) => NameBox.Focus();
	}

	private void Header_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (e.ButtonState == MouseButtonState.Pressed)
			DragMove();
	}

	private void CancelButton_Click(object sender, RoutedEventArgs e) => DialogResult = false;
}