using Didyar.Tozin.WindowsApp.Services;
using Didyar.Tozin.WindowsApp.Services.Implementations;
using Didyar.Tozin.WindowsApp.Services.Interfaces;
using Didyar.Tozin.WindowsApp.ViewModels;
using Didyar.Tozin.WindowsApp.Views.Windows;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Didyar.Tozin.WindowsApp.Data;
using Didyar.Tozin.WindowsApp.Models.Enums;

namespace Didyar.Tozin.WindowsApp;

public partial class App : Application
{
	private readonly IHost _host;

	public App()
	{
		SetGlobalFont();

		var builder = Host.CreateApplicationBuilder();

		builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

		ConfigureServices(builder.Configuration, builder.Services);

		builder.Logging.ClearProviders();

		_host = builder.Build();
	}

	private static void ConfigureServices(IConfiguration configuration, IServiceCollection services)
	{
		var apiSettings = configuration.GetSection("ApiSettings").Get<ApiSettings>() ?? new ApiSettings();
		services.AddSingleton(apiSettings);

		var plateSettings = configuration.GetSection("PlateRecognition").Get<PlateRecognitionSettings>() ?? new PlateRecognitionSettings();
		services.AddSingleton(plateSettings);

		services.AddSingleton<AuthSession>();
		services.AddTransient<AuthTokenHandler>();

		services.AddHttpClient<IApiService, ApiService>(client =>
		{
			client.BaseAddress = new Uri(apiSettings.BaseUrl);
			client.Timeout = TimeSpan.FromSeconds(apiSettings.TimeoutSeconds);
		}).AddHttpMessageHandler<AuthTokenHandler>();

		services.AddHttpClient<IPlateRecognitionService, PlateRecognitionService>(client =>
		{
			client.Timeout = TimeSpan.FromSeconds(Math.Max(3, plateSettings.TimeoutSeconds));
		});

		// Local database (SQLite)
		services.AddSingleton<LocalDatabase>();
		services.AddSingleton<ILocalUserStore, LocalUserStore>();
		services.AddSingleton<ILocalCatalogStore, LocalCatalogStore>();
		services.AddSingleton<ILocalSyncStore, LocalSyncStore>();
		services.AddSingleton<ILocalWeighingStore, LocalWeighingStore>();

		// Services
		services.AddTransient<IAuthService, AuthService>();
		services.AddSingleton<IWindowService, WindowService>();
		services.AddTransient<IStationService, StationService>();
		services.AddTransient<IBasicDataService, BasicDataService>();
		services.AddTransient<IVehicleTypeService, VehicleTypeService>();
		services.AddTransient<IScaleService, SerialScaleService>();
		services.AddTransient<ISyncService, SyncService>();
		services.AddTransient<IWeighingService, WeighingService>();
		services.AddSingleton<IRememberedLoginStore, RememberedLoginStore>();
		services.AddSingleton<IPrintSettingsStore, PrintSettingsStore>();
		services.AddTransient<IPrintService, PrintService>();
		services.AddTransient<IReceiptNumberService, ReceiptNumberService>();

		// ViewModels + Windows
		services.AddTransient<LoginViewModel>();
		services.AddTransient<LoginWindow>();

		services.AddTransient<MainViewModel>();
		services.AddTransient<MainWindow>();

		// پنجره‌های منو (هر ViewModel ← یک Window)
		var windows = new WindowRegistry();
		services.AddSingleton(windows);
		windows.Add<RegisterWeighingViewModel, RegisterWeighingWindow>(services); 
		windows.Add<AddItemDialogViewModel, AddItemDialogWindow>(services);
		windows.Add<SyncViewModel, SyncWindow>(services);
		windows.Add<CompletedWeighingsViewModel, CompletedWeighingsWindow>(services);
		windows.Add<WeighingDetailsViewModel, WeighingDetailsWindow>(services);
		windows.Add<PrintSettingsViewModel, PrintSettingsWindow>(services);
		windows.Add<WeighingEditViewModel, WeighingEditWindow>(services);
	}

	protected override async void OnStartup(StartupEventArgs e)
	{
		base.OnStartup(e);

		// تا وقتی پنجره‌ها بسته می‌شن (مثلاً هنگام Logout) برنامه خاموش نشه
		ShutdownMode = ShutdownMode.OnExplicitShutdown;

		await _host.StartAsync();

		try
		{
			_host.Services.GetRequiredService<LocalDatabase>().Initialize();
		}
		catch (Exception ex)
		{
			_host.Services.GetRequiredService<IWindowService>().ShowMessage(
				$"ساخت یا باز کردن دیتابیس محلی ممکن نشد؛ برنامه بدون حالت آفلاین اجرا می‌شود.\n{ex.Message}",
				"دیتابیس محلی",
				DialogKind.Warning);
		}

		var autoLogin = false;
		try
		{
			autoLogin = await _host.Services.GetRequiredService<IAuthService>().TryRestoreAsync();
		}
		catch
		{
		}


		while (true)
		{
			if (!autoLogin)
			{
				var loginWindow = _host.Services.GetRequiredService<LoginWindow>();
				MainWindow = loginWindow;

				if (loginWindow.ShowDialog() != true)
					break; // کاربر بدون ورود پنجره را بست
			}

			autoLogin = false; // بعد از Logout باید دوباره لاگین کند

			var mainWindow = _host.Services.GetRequiredService<MainWindow>();
			MainWindow = mainWindow;

			if (mainWindow.ShowDialog() != true)
				break; // کاربر برنامه را بست (نه Logout)
		}

		Shutdown();
	}

	protected override async void OnExit(ExitEventArgs e)
	{
		await _host.StopAsync();
		_host.Dispose();

		base.OnExit(e);
	}

	private static void SetGlobalFont()
	{
		var font = new FontFamily("Vazirmatn FD");

		var windowStyle = new Style(typeof(Window));
		windowStyle.Setters.Add(new Setter(Control.FontFamilyProperty, font));

		FrameworkElement.StyleProperty.OverrideMetadata(
			typeof(Window), new FrameworkPropertyMetadata(windowStyle));
	}
}