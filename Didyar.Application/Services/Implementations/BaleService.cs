using Didyar.Application.Repositories.Identitty;
using Didyar.Application.Services.Interfaces;
using Didyar.Domain.DTOs.Bale;
using Microsoft.Extensions.Configuration;
using System.Collections.Concurrent;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Didyar.Application.Services.Implementations;

public class BaleService : IBaleService
{
	private readonly string _baseUrl;
	private readonly string _botToken;
	private readonly string _chatIds;
	private readonly string _webhookSecret;

	private readonly IPersonRepository _personRepository;
	private readonly HttpClient _httpClient;
	private readonly ISmsService _smsService;

	public BaleService(
		IConfiguration configuration,
		HttpClient httpClient,
		ISmsService smsService,
		IPersonRepository personRepository)
	{
		_baseUrl = (configuration["Bale:BaseUrl"] ?? "https://tapi.bale.ai")
			.TrimEnd('/');

		_botToken = configuration["Bale:BotToken"] ?? string.Empty;
		_chatIds = configuration["Bale:ChatIds"] ?? string.Empty;
		_webhookSecret = configuration["Bale:WebhookSecret"] ?? string.Empty;

		_httpClient = httpClient;
		_smsService = smsService;
		_personRepository = personRepository;
	}

	private string GetApiUrl(string method)
	{
		return $"{_baseUrl}/bot{_botToken}/{method}";
	}

	#region Event Notification

	public async Task SendEventAsync(string message, byte[] imageBytes, string[]? chatIds)
	{
		if(chatIds == null || chatIds.Length == 0)
		{
			chatIds = _chatIds
			.Split(',', StringSplitOptions.RemoveEmptyEntries |
						StringSplitOptions.TrimEntries);
		} 

		foreach (var chatId in chatIds)
		{
			var parts = chatId.Split(':');

			var cId = parts[0];
			var messageThreadId = parts.Length > 1 ? parts[1] : null;

			using var form = new MultipartFormDataContent();

			form.Add(new StringContent(cId), "chat_id");
			form.Add(new StringContent(message), "caption");
			form.Add(new StringContent("HTML"), "parse_mode");

			form.Add(
				new ByteArrayContent(imageBytes),
				"photo",
				"image.jpg");

			if (!string.IsNullOrWhiteSpace(messageThreadId))
			{
				form.Add(
					new StringContent(messageThreadId),
					"message_thread_id");
			}

			using var response = await _httpClient.PostAsync(
				GetApiUrl("sendPhoto"),
				form);

			response.EnsureSuccessStatusCode();
		}
	}

	#endregion

	#region Send Message

	public async Task SendMessageAsync(long chatId, string message)
	{
		var data = new
		{
			chat_id = chatId,
			text = message
		};

		await CallApiAsync("sendMessage", data);
	}

	private async Task CallApiAsync(string method, object data)
	{
		using var response = await _httpClient.PostAsJsonAsync(
			GetApiUrl(method),
			data);

		response.EnsureSuccessStatusCode();

		var result = await response.Content.ReadFromJsonAsync<JsonElement>();

		if (!result.TryGetProperty("ok", out var ok) || !ok.GetBoolean())
		{
			var error = result.TryGetProperty("description", out var description)
				? description.GetString()
				: "Unknown Bale API error";

			throw new Exception($"Bale API Error: {error}");
		}
	}

	#endregion

	#region Webhook

	public async Task SetWebhookAsync(string webhookUrl)
	{
		await CallApiAsync("setWebhook", new
		{
			url = webhookUrl
		});
	}

	public async Task HandleUpdateAsync(BaleUpdate update)
	{
		if (update.CallbackQuery != null)
		{
			await HandleCallbackAsync(update.CallbackQuery);
			return;
		}

		if (update.Message != null)
		{
			await HandleMessageAsync(update.Message);
		}
	}

	#endregion

	#region Callback

	private async Task HandleCallbackAsync(BaleCallbackQuery callback)
	{
		var chat = callback.Message?.Chat;

		if (chat == null)
			return;

		// پاسخ به Callback برای بستن حالت انتظار دکمه
		await CallApiAsync("answerCallbackQuery", new
		{
			callback_query_id = callback.Id
		});

		if (callback.Data == "activate_alerts")
		{
			var session = BaleSessions.Users.GetOrAdd(
				chat.Id,
				_ => new BaleUserSession());

			session.State = BaleUserState.WaitingForMobile;
			session.Mobile = null;
			session.OtpHash = null;
			session.Attempts = 0;

			await SendMessageAsync(
				chat.Id,
				"لطفاً شماره موبایل ثبت‌شده در سامانه را وارد کنید.\n\n" +
				"مثال: 09123456789");
		}
	}

	#endregion

	#region Message

	private async Task HandleMessageAsync(BaleMessage message)
	{
		if (message.Chat == null || message.From == null)
			return;

		if (message.Chat.Type != "private")
			return;

		var chatId = message.Chat.Id;
		var text = message.Text?.Trim();

		if (string.IsNullOrWhiteSpace(text))
			return;

		if (text.StartsWith("/start", StringComparison.OrdinalIgnoreCase))
		{
			await SendWelcomeAsync(chatId);
			return;
		}

		var session = BaleSessions.Users.GetOrAdd(
			chatId,
			_ => new BaleUserSession());

		switch (session.State)
		{
			case BaleUserState.WaitingForMobile:
				await HandleMobileAsync(chatId, session, text);
				break;

			case BaleUserState.WaitingForOtp:
				await HandleOtpAsync(chatId, session, text);
				break;

			default:
				await SendWelcomeAsync(chatId);
				break;
		}
	}

	private async Task SendWelcomeAsync(long chatId)
	{
		var keyboard = new
		{
			inline_keyboard = new[]
			{
				new[]
				{
					new
					{
						text = "🔔 فعال‌سازی هشدارهای سامانه",
						callback_data = "activate_alerts"
					}
				}
			}
		};

		var data = new
		{
			chat_id = chatId,
			text =
				"سلام 👋\n\n" +
				"به ربات هوشمند نظارت تصویری دیدیار خوش آمدید.\n\n" +
				"برای دریافت هشدارهای سامانه، حساب کاربری خود را فعال کنید.",
			reply_markup = keyboard
		};

		await CallApiAsync("sendMessage", data);
	}

	#endregion

	#region Mobile Verification

	private async Task HandleMobileAsync(
		long chatId,
		BaleUserSession session,
		string input)
	{
		var mobile = NormalizeMobile(input);

		if (mobile == null)
		{
			await SendMessageAsync(
				chatId,
				"شماره موبایل معتبر نیست.\nلطفاً شماره را به شکل 09123456789 وارد کنید.");

			return;
		}

		var isRegistered = await _personRepository.IsPhoneNumberExists(mobile);

		if (!isRegistered)
		{
			await SendMessageAsync(
				chatId,
				"این شماره موبایل در سامانه ثبت نشده است.\nلطفاً شماره دیگری وارد کنید.");

			return;
		}

		var otp = RandomNumberGenerator
			.GetInt32(100000, 1000000)
			.ToString();

		session.Mobile = mobile;
		session.OtpHash = HashOtp(otp);
		session.OtpExpiry = DateTime.UtcNow.AddMinutes(3);
		session.Attempts = 0;
		session.State = BaleUserState.WaitingForOtp;

		await _smsService.SendOtpCode(mobile, otp);

		await SendMessageAsync(
			chatId,
			"کد تأیید برای شما پیامک شد.\n\nلطفاً کد ۶ رقمی را وارد کنید.");
	}

	#endregion

	#region OTP Verification

	private async Task HandleOtpAsync(
		long chatId,
		BaleUserSession session,
		string input)
	{
		if (session.OtpExpiry < DateTime.UtcNow)
		{
			session.State = BaleUserState.WaitingForMobile;
			session.OtpHash = null;

			await SendMessageAsync(
				chatId,
				"مهلت کد تأیید به پایان رسیده است.\nلطفاً شماره موبایل خود را مجدداً وارد کنید.");

			return;
		}

		var otp = NormalizeDigits(input);

		if (otp.Length != 6 || !otp.All(char.IsDigit))
		{
			await SendMessageAsync(
				chatId,
				"کد تأیید باید یک عدد ۶ رقمی باشد.");

			return;
		}

		var inputHash = HashOtp(otp);

		var isValid = CryptographicOperations.FixedTimeEquals(
			Convert.FromHexString(inputHash),
			Convert.FromHexString(session.OtpHash!));

		if (!isValid)
		{
			session.Attempts++;

			if (session.Attempts >= 5)
			{
				BaleSessions.Users.TryRemove(chatId, out _);

				await SendMessageAsync(
					chatId,
					"تعداد تلاش‌های ناموفق بیش از حد مجاز است.\nبرای شروع مجدد دستور /start را ارسال کنید.");

				return;
			}

			await SendMessageAsync(
				chatId,
				$"کد تأیید اشتباه است. تعداد تلاش باقی‌مانده: {5 - session.Attempts}");

			return;
		}

		await _personRepository.RegisterBaleChatId(session.Mobile!, chatId.ToString());

		BaleSessions.Users.TryRemove(chatId, out _);

		await SendMessageAsync(
			chatId,
			"✅ حساب کاربری شما با موفقیت فعال شد.\n\n" +
			"از این پس هشدارهای سامانه دیدیار از طریق بله برای شما ارسال می‌شود.");
	}

	#endregion

	#region Helpers

	private static string? NormalizeMobile(string input)
	{
		var value = NormalizeDigits(input);

		value = value.Replace(" ", "")
					 .Replace("-", "")
					 .Replace("+", "");

		if (value.StartsWith("0098"))
			value = value[2..];

		if (value.StartsWith("98"))
			value = "0" + value[2..];

		return Regex.IsMatch(value, @"^09\d{9}$")
			? value
			: null;
	}

	private static string NormalizeDigits(string input)
	{
		return input
			.Replace('۰', '0').Replace('۱', '1')
			.Replace('۲', '2').Replace('۳', '3')
			.Replace('۴', '4').Replace('۵', '5')
			.Replace('۶', '6').Replace('۷', '7')
			.Replace('۸', '8').Replace('۹', '9')
			.Replace('٠', '0').Replace('١', '1')
			.Replace('٢', '2').Replace('٣', '3')
			.Replace('٤', '4').Replace('٥', '5')
			.Replace('٦', '6').Replace('٧', '7')
			.Replace('٨', '8').Replace('٩', '9');
	}

	private static string HashOtp(string otp)
	{
		return Convert.ToHexString(
			SHA256.HashData(Encoding.UTF8.GetBytes(otp)));
	}

	#endregion
}