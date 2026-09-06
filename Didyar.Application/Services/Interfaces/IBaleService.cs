namespace Didyar.Application.Services.Interfaces;

public interface IBaleService
{
	Task SendEventAsync(string message, byte[] imageBytes);
}
