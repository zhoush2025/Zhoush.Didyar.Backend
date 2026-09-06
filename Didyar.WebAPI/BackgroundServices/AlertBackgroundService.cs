using Didyar.Application.Repositories.Data;
using Didyar.Application.Services.Interfaces;

namespace Didyar.WebAPI.BackgroundServices;

public class AlertBackgroundService : BackgroundService
{
	private readonly IServiceProvider _serviceProvider;
	private readonly IAlertQueue _queue;

	public AlertBackgroundService(
		IServiceProvider serviceProvider,
		IAlertQueue queue)
	{
		_serviceProvider = serviceProvider;
		_queue = queue;
	}

	protected override async Task ExecuteAsync(CancellationToken stoppingToken)
	{
		while (!stoppingToken.IsCancellationRequested)
		{
			var item = await _queue.DequeueAsync(stoppingToken);

			try
			{
				using var scope = _serviceProvider.CreateScope();

				if(item.PlaqueItem != null)
				{
					var repository = scope.ServiceProvider
					.GetRequiredService<IPlaqueDetectionRepository>();

					await repository.SendDetectedPlaqueEvents(item);
				}
				else
				{
					var repository = scope.ServiceProvider
					.GetRequiredService<IFaceRecognitionRepository>();

					await repository.SendDetectedFaceEvents(item);
				}
			}
			catch (Exception ex)
			{
			}
		}
	}
}
