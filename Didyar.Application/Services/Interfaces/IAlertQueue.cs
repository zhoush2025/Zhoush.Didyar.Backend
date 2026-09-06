using Didyar.Domain.DTOs.Events.Alerts;

namespace Didyar.Application.Services.Interfaces;

public interface IAlertQueue
{
	ValueTask QueueAsync(AlertQueueItem item);

	ValueTask<AlertQueueItem> DequeueAsync(CancellationToken cancellationToken);
}
