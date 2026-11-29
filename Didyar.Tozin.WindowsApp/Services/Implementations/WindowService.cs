using Didyar.Tozin.WindowsApp.Models.Enums;
using Didyar.Tozin.WindowsApp.Services.Interfaces;
using Didyar.Tozin.WindowsApp.Views.Windows;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace Didyar.Tozin.WindowsApp.Services.Implementations;

public class WindowService : IWindowService
{
	private readonly IServiceProvider _provider;
	private readonly WindowRegistry _registry;

	public WindowService(IServiceProvider provider, WindowRegistry registry)
	{
		_provider = provider;
		_registry = registry;
	}

	public void ShowMessage(string message, string title = "پیام", DialogKind kind = DialogKind.Info)
		=> ShowMessageDialog(title, message, kind, "تأیید", null);

	public bool Confirm(
		string message,
		string title = "تأیید",
		DialogKind kind = DialogKind.Question,
		string confirmText = "تأیید",
		string cancelText = "انصراف")
		=> ShowMessageDialog(title, message, kind, confirmText, cancelText) == true;

	public bool? ShowDialog<TViewModel>() where TViewModel : class
		=> ShowDialog<TViewModel>(_ => { });

	public bool? ShowDialog<TViewModel>(Action<TViewModel> configure) where TViewModel : class
	{
		var windowType = _registry.GetWindowType(typeof(TViewModel));
		var window = (Window)_provider.GetRequiredService(windowType);

		if (window.DataContext is not TViewModel viewModel)
			throw new InvalidOperationException(
				$"DataContext پنجره‌ی {windowType.Name} باید از نوع {typeof(TViewModel).Name} باشد.");

		configure(viewModel);

		window.Owner = GetActiveWindow();
		return window.ShowDialog();
	}

	private static bool? ShowMessageDialog(
		string title, string message, DialogKind kind, string confirmText, string? cancelText)
	{
		var dialog = new MessageDialogWindow(title, message, kind, confirmText, cancelText);

		var owner = GetActiveWindow();
		if (owner is not null)
		{
			dialog.Owner = owner;
		}
		else
		{
			dialog.WindowStartupLocation = WindowStartupLocation.CenterScreen;
		}

		return dialog.ShowDialog();
	}

	private static Window? GetActiveWindow() =>
		Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive)
		?? Application.Current.MainWindow;
}