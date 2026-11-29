using Didyar.Application.Repositories.Core;
using Didyar.Application.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Didyar.WebAPI.BackgroundServices;

public class SoftwareMonitorService : BackgroundService
{
	private readonly IServiceScopeFactory _scopeFactory;
	private readonly ILogger<SoftwareMonitorService> _logger;

	public SoftwareMonitorService(
		IServiceScopeFactory scopeFactory,
		ILogger<SoftwareMonitorService> logger)
	{
		_scopeFactory = scopeFactory;
		_logger = logger;
	}

	protected override async Task ExecuteAsync(
		CancellationToken stoppingToken)
	{
		using var timer = new PeriodicTimer(
			TimeSpan.FromSeconds(2)
		);

		while (await timer.WaitForNextTickAsync(stoppingToken))
		{
			try
			{
				await CheckSoftwares(stoppingToken);
			}
			catch (OperationCanceledException)
				when (stoppingToken.IsCancellationRequested)
			{
				break;
			}
			catch (Exception ex)
			{
				_logger.LogError(
					ex,
					"Error while monitoring softwares"
				);
			}
		}
	}

	private async Task CheckSoftwares(
		CancellationToken cancellationToken)
	{
		using var scope = _scopeFactory.CreateScope();

		var softwareRepository = scope.ServiceProvider
			.GetRequiredService<ISoftwareRepository>();

		var smsService = scope.ServiceProvider
			.GetRequiredService<ISmsService>();

		var now = DateTime.Now;

		var softwares = await softwareRepository.Entities
			.Where(x =>
				x.LastPingDateTime != null &&
				!x.IsOfflineAlertSent &&
				x.LastPingDateTime.Value.AddSeconds(
					x.PingInterval
				) < now
			)
			.ToListAsync(cancellationToken);

		foreach (var software in softwares)
		{
			await smsService.SendSoftwareDisconnect("09924920696", software.Title);

			software.IsOfflineAlertSent = true;

			await softwareRepository.UpdateAsync(
				software,
				cancellationToken,
				clearChangeTracker: false
			);
		}
	}
}
