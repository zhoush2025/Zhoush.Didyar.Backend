using Didyar.Tozin.WindowsApp.ViewModels;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;

namespace Didyar.Tozin.WindowsApp.Views.Windows;

public partial class SyncWindow : Window
{
	private readonly SyncViewModel _viewModel;

	public SyncWindow(SyncViewModel viewModel)
	{
		InitializeComponent();
		DialogScale.Apply(this, RootScale);

		_viewModel = viewModel;
		DataContext = viewModel;

		// وقتی ViewModel رمز را خالی کرد (بعد از ورود موفق)، کادر رمز هم پاک شود
		_viewModel.PropertyChanged += (_, e) =>
		{
			if (e.PropertyName == nameof(SyncViewModel.Password)
				&& string.IsNullOrEmpty(_viewModel.Password)
				&& PasswordBox.Password.Length > 0)
			{
				PasswordBox.Clear();
			}
		};

		Loaded += (_, _) =>
		{
			if (_viewModel.NeedsLogin)
				PasswordBox.Focus();
		};
	}

	private void Header_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (e.ButtonState == MouseButtonState.Pressed)
			DragMove();
	}

	private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
		=> _viewModel.Password = PasswordBox.Password;

	private void CloseButton_Click(object sender, RoutedEventArgs e) => Close();

	/// <summary>وسط ارسال/دریافت بستن پنجره مجاز نیست (ممکن است ارسال نیمه‌کاره بماند).</summary>
	protected override void OnClosing(CancelEventArgs e)
	{
		if (_viewModel.IsBusy && !_forceClose)
			e.Cancel = true;

		base.OnClosing(e);
	}

	private bool _forceClose;

	public void ForceClose()
	{
		_forceClose = true;
		Close();
	}
}