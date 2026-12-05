using Didyar.Tozin.WindowsApp.Data;
using Didyar.Tozin.WindowsApp.Helpers;
using Didyar.Tozin.WindowsApp.Models.Api;
using Didyar.Tozin.WindowsApp.Models.Auth;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace Didyar.Tozin.WindowsApp.Services.Implementations;

public class AuthTokenHandler : DelegatingHandler
{
	private const string RefreshPath = "Account/RefreshToken";

	private readonly AuthSession _session;
	private readonly IRememberedLoginStore _remembered;
	private readonly ApiSettings _settings;

	// فقط یک رفرش هم‌زمان؛ بقیه‌ی درخواست‌ها منتظر نتیجه‌ی همان می‌مانند
	private static readonly SemaphoreSlim RefreshLock = new(1, 1);

	// HttpClient جدا و بدون handler، تا رفرش دوباره از همین handler رد نشود
	private static readonly HttpClient RefreshClient = new();

	public AuthTokenHandler(AuthSession session, IRememberedLoginStore remembered, ApiSettings settings)
	{
		_session = session;
		_remembered = remembered;
		_settings = settings;
	}

	protected override async Task<HttpResponseMessage> SendAsync(
		HttpRequestMessage request, CancellationToken cancellationToken)
	{
		var tokenUsed = _session.Token;
		var canRefresh = CanRefresh(request);

		// بدنه را از قبل کپی می‌کنیم؛ بعد از اولین ارسال دیگر قابل خواندن نیست
		byte[]? bodyBytes = null;
		if (canRefresh && request.Content is not null)
			bodyBytes = await request.Content.ReadAsByteArrayAsync(cancellationToken);

		ApplyHeaders(request, tokenUsed);
		var response = await base.SendAsync(request, cancellationToken);

		if (response.StatusCode != HttpStatusCode.Unauthorized || !canRefresh)
			return response;

		if (!await TryRefreshAsync(tokenUsed, cancellationToken))
			return response;

		// رفرش موفق ← همان درخواست با توکن جدید دوباره ارسال می‌شود
		response.Dispose();
		using var retry = CloneRequest(request, bodyBytes);
		ApplyHeaders(retry, _session.Token);
		return await base.SendAsync(retry, cancellationToken);
	}

	private bool CanRefresh(HttpRequestMessage request)
	{
		if (!_session.IsAuthenticated || string.IsNullOrEmpty(_session.RefreshToken))
			return false;

		// ۴۰۱ در لاگین یعنی رمز اشتباه؛ رفرش هم که خودش حلقه می‌شود
		var path = request.RequestUri?.AbsolutePath ?? string.Empty;
		return !path.EndsWith("/Account/login", StringComparison.OrdinalIgnoreCase)
			&& !path.EndsWith("/" + RefreshPath, StringComparison.OrdinalIgnoreCase);
	}

	private void ApplyHeaders(HttpRequestMessage request, string? token)
	{
		if (string.IsNullOrEmpty(token))
			return;

		request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

		request.Headers.Remove("Companyid");
		//request.Headers.Add("Companyid", "61f6d9d9-7590-49db-989f-2548582b091b");
		request.Headers.Add("Companyid", _session.User?.CompanyId.ToString());
	}

	/// <summary>
	/// اگر در همین فاصله درخواست دیگری توکن را عوض کرده باشد (توکن فعلی ≠ توکنی که رد شد)،
	/// دوباره رفرش نمی‌کنیم و همان توکن جدید استفاده می‌شود.
	/// </summary>
	private async Task<bool> TryRefreshAsync(string? rejectedToken, CancellationToken ct)
	{
		await RefreshLock.WaitAsync(ct);
		try
		{
			if (!string.Equals(_session.Token, rejectedToken, StringComparison.Ordinal))
				return _session.IsAuthenticated;

			var refreshToken = _session.RefreshToken;
			if (string.IsNullOrEmpty(refreshToken) || string.IsNullOrEmpty(rejectedToken))
				return false;

			try
			{
				var url = new Uri(new Uri(_settings.BaseUrl), RefreshPath);
				using var response = await RefreshClient.PostAsJsonAsync(
					url,
					new RefreshTokenRequest { Token = rejectedToken, RefreshToken = refreshToken },
					JsonDefaults.Options,
					ct);

				var raw = await response.Content.ReadAsStringAsync(ct);
				var parsed = ParseRefresh(raw);

				if (parsed is null)
				{
					// سرور صراحتاً رد کرد (نه قطعی شبکه) ← توکن باطل است
					if (response.StatusCode is HttpStatusCode.Unauthorized
						or HttpStatusCode.BadRequest or HttpStatusCode.Forbidden)
					{
						_remembered.Clear();
						_session.RaiseSessionExpired();
					}

					return false;
				}

				var newRefresh = string.IsNullOrEmpty(parsed.RefreshToken) ? refreshToken : parsed.RefreshToken;
				_session.UpdateTokens(parsed.Token, newRefresh);

				// اگر «مرا به خاطر بسپار» فعال است، توکن‌های جدید هم ذخیره شوند
				if (_remembered.Load() is { } saved)
					_remembered.Save(saved with { Token = parsed.Token, RefreshToken = newRefresh });

				return true;
			}
			catch (Exception)
			{
				// قطعی شبکه و ... ← همان ۴۰۱ اصلی به caller برمی‌گردد
				return false;
			}
		}
		finally
		{
			RefreshLock.Release();
		}
	}

	/// <summary>پاسخ را هم به شکل ApiResponse{Data} و هم به شکل ساده‌ی {token, refreshToken} می‌خواند.</summary>
	private static RefreshTokenResponse? ParseRefresh(string raw)
	{
		if (string.IsNullOrWhiteSpace(raw))
			return null;

		try
		{
			var wrapped = JsonSerializer.Deserialize<ApiResponse<RefreshTokenResponse>>(raw, JsonDefaults.Options);
			if (wrapped?.Data is { Token.Length: > 0 } data)
				return data;

			var plain = JsonSerializer.Deserialize<RefreshTokenResponse>(raw, JsonDefaults.Options);
			return plain is { Token.Length: > 0 } ? plain : null;
		}
		catch (JsonException)
		{
			return null;
		}
	}

	private static HttpRequestMessage CloneRequest(HttpRequestMessage original, byte[]? bodyBytes)
	{
		var clone = new HttpRequestMessage(original.Method, original.RequestUri)
		{
			Version = original.Version
		};

		foreach (var header in original.Headers)
			clone.Headers.TryAddWithoutValidation(header.Key, header.Value);

		if (bodyBytes is not null)
		{
			clone.Content = new ByteArrayContent(bodyBytes);
			if (original.Content is not null)
			{
				foreach (var header in original.Content.Headers)
					clone.Content.Headers.TryAddWithoutValidation(header.Key, header.Value);
			}
		}

		return clone;
	}
}