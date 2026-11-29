using Didyar.Tozin.WindowsApp.Models.Enums;
using Didyar.Tozin.WindowsApp.Services.Interfaces;
using MahApps.Metro.IconPacks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace Didyar.Tozin.WindowsApp.Views.Windows;

public partial class MessageDialogWindow : Window
{
	public MessageDialogWindow(
		string title, string message, DialogKind kind, string confirmText, string? cancelText = null)
	{
		InitializeComponent();
		DialogScale.Apply(this, RootScale);

		TitleText.Text = title;
		MessageText.Text = message;
		ConfirmButton.Content = confirmText;

		if (cancelText is null)
		{
			// پیام ساده: فقط یک دکمه؛ Esc هم پنجره را می‌بندد
			CancelButton.Visibility = Visibility.Collapsed;
			CancelButton.IsCancel = false;
			ConfirmButton.IsCancel = true;
		}
		else
		{
			CancelButton.Content = cancelText;
		}

		// (رنگ اصلی، رنگ زمینه‌ی آیکن، رنگ متن دکمه، آیکن)
		var (accent, soft, onAccent, icon) = kind switch
		{
			DialogKind.Success => ("#15803D", "#DCFCE7", "#FFFFFF", PackIconMaterialKind.CheckCircleOutline),
			DialogKind.Warning => ("#F59E0B", "#FEF3C7", "#111827", PackIconMaterialKind.AlertOutline),
			DialogKind.Error => ("#DC2626", "#FEE2E2", "#FFFFFF", PackIconMaterialKind.CloseCircleOutline),
			DialogKind.Question => ("#2F6FA3", "#E6EEF6", "#FFFFFF", PackIconMaterialKind.HelpCircleOutline),
			_ => ("#2F6FA3", "#E6EEF6", "#FFFFFF", PackIconMaterialKind.InformationOutline)
		};

		var accentBrush = ToBrush(accent);
		AccentBar.Background = accentBrush;
		IconBadge.Background = ToBrush(soft);
		Icon.Kind = icon;
		// آیکن روی زمینه‌ی روشن: برای هشدار از رنگ تیره‌تر استفاده می‌کنیم تا خوانا باشد
		Icon.Foreground = kind == DialogKind.Warning ? ToBrush("#B45309") : accentBrush;
		ConfirmButton.Background = accentBrush;
		ConfirmButton.Foreground = ToBrush(onAccent);
	}

	private static Brush ToBrush(string hex) =>
		(Brush)new BrushConverter().ConvertFromString(hex)!;

	private void ConfirmButton_Click(object sender, RoutedEventArgs e) => DialogResult = true;

	private void CancelButton_Click(object sender, RoutedEventArgs e) => DialogResult = false;

	protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		base.OnMouseLeftButtonDown(e);

		if (e.ButtonState == MouseButtonState.Pressed)
			DragMove();
	}
}