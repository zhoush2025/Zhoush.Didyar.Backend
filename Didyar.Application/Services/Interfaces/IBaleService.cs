using Didyar.Domain.DTOs.Bale;

namespace Didyar.Application.Services.Interfaces;

public interface IBaleService
{
	Task SendEventAsync(string message, byte[] imageBytes, string[]? chatIds);

	Task SendMessageAsync(long chatId, string message);

	Task HandleUpdateAsync(BaleUpdate update);

	Task SetWebhookAsync(string webhookUrl);
}
