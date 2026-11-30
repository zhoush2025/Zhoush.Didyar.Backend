using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Didyar.Tozin.WindowsApp.Services.Interfaces;

namespace Didyar.Tozin.WindowsApp.ViewModels;

public partial class LoginViewModel : ObservableObject
{
	private readonly IAuthService _auth;

	public LoginViewModel(IAuthService auth)
	{
		_auth = auth;
	}

	[ObservableProperty]
	[NotifyCanExecuteChangedFor(nameof(LoginCommand))]
	private string _username = string.Empty;

	[ObservableProperty]
	[NotifyCanExecuteChangedFor(nameof(LoginCommand))]
	private string _password = string.Empty;

	[ObservableProperty]
	[NotifyCanExecuteChangedFor(nameof(LoginCommand))]
	private bool _isBusy;

	[ObservableProperty]
	private string? _errorMessage;

	[ObservableProperty]
	private bool _rememberMe;

	/// <summary>بعد از لاگین موفق، View این رویداد را می‌گیرد و پنجره را می‌بندد.</summary>
	public event Action? LoginSucceeded;

	private bool CanLogin() =>
		!IsBusy &&
		!string.IsNullOrWhiteSpace(Username) &&
		!string.IsNullOrWhiteSpace(Password);

	[RelayCommand(CanExecute = nameof(CanLogin))]
	private async Task LoginAsync()
	{
		IsBusy = true;
		ErrorMessage = null;

		try
		{
			var result = await _auth.LoginAsync(Username.Trim(), Password, RememberMe);

			if (result.IsSuccess)
				LoginSucceeded?.Invoke();
			else
				ErrorMessage = result.GetErrorText();
		}
		finally
		{
			IsBusy = false;
		}
	}
}
