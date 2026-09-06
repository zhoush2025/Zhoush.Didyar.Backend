namespace Didyar.Application.Services.Interfaces;

public interface ITelegramService
{
	Task SendEventAsync(string message, byte[] imageBytes);
}
