using System.Windows;
using System.Windows.Input;

namespace Didyar.Tozin.WindowsApp.Views.Windows;

public partial class CameraFullScreenWindow : Window
{
	public CameraFullScreenWindow(string? source, string title, string idleText)
	{
		InitializeComponent();

		TitleText.Text = title;
		Player.IdleText = idleText;
		Player.Source = source;   // Loaded که شد، خودش وصل می‌شود

		// مثل بقیه‌ی پنجره‌ها: کل صفحه را بگیرد ولی نوار وظیفه را نپوشاند
		var area = SystemParameters.WorkArea;
		MaxWidth = area.Width;
		MaxHeight = area.Height;
	}

	protected override void OnPreviewKeyDown(KeyEventArgs e)
	{
		base.OnPreviewKeyDown(e);

		if (e.Key == Key.Escape)
		{
			Close();
			e.Handled = true;
		}
	}

	private void Player_MouseLeftButtonUp(object sender, MouseButtonEventArgs e) => Close();

	private void Close_Click(object sender, RoutedEventArgs e) => Close();
}