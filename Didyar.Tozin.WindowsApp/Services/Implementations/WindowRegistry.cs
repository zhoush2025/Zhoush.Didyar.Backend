using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace Didyar.Tozin.WindowsApp.Services.Implementations;

/// <summary>نگاشت ViewModel ← Window. ثبت در DI هم همین‌جا انجام می‌شود.</summary>
public class WindowRegistry
{
	private readonly Dictionary<Type, Type> _map = new();

	public void Add<TViewModel, TWindow>(IServiceCollection services)
		where TViewModel : class
		where TWindow : Window
	{
		_map[typeof(TViewModel)] = typeof(TWindow);
		services.AddTransient<TViewModel>();
		services.AddTransient<TWindow>();
	}

	public Type GetWindowType(Type viewModelType) =>
		_map.TryGetValue(viewModelType, out var windowType)
			? windowType
			: throw new InvalidOperationException(
				$"برای {viewModelType.Name} هیچ پنجره‌ای ثبت نشده است.");
}
