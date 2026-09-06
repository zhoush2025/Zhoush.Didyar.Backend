using Didyar.Application.Services.Interfaces;
using Microsoft.Extensions.Configuration;

namespace Didyar.Application.Services.Implementations;

public class TelegramService : ITelegramService
{
	private readonly string _baseUrl;
	private readonly string _botToken;
	private readonly string _chatIds;

	public TelegramService(IConfiguration configuration)
	{
		_baseUrl = configuration["Telegram:BaseUrl"] ?? string.Empty;
		_botToken = configuration["Telegram:BotToken"] ?? string.Empty;
		_chatIds = configuration["Telegram:ChatIds"] ?? string.Empty;
	}

	public async Task SendEventAsync(string message, byte[] imageBytes)
	{
		List<string> chatIds = _chatIds.Split(',').ToList();

		foreach (string chatId in chatIds) 
		{
			using var client = new HttpClient();

			var url = $"{_baseUrl}/bot{_botToken}/sendPhoto";

			var cId = chatId.Split(':')[0];

			var messageThreadId = chatId.Contains(':') ? chatId.Split(':')[1] : null;

			using var form = new MultipartFormDataContent();
			form.Add(new StringContent(chatId), "chat_id");
			form.Add(new StringContent(message), "caption");
			form.Add(new StringContent("HTML"), "parse_mode");
			form.Add(new ByteArrayContent(imageBytes), "photo", "image.jpg");

			if (messageThreadId != null)
			{
				form.Add(new StringContent(messageThreadId), "message_thread_id");
			}

			await client.PostAsync(url, form);
		}
	}
}
