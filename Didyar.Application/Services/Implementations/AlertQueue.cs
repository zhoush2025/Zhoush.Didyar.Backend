using Didyar.Application.Services.Interfaces;
using Didyar.Domain.DTOs.Events.Alerts;
using System.Threading.Channels;

namespace Didyar.Application.Services.Implementations;

public class AlertQueue : IAlertQueue
{
	private readonly Channel<AlertQueueItem> _queue =
		Channel.CreateUnbounded<AlertQueueItem>();

	public ValueTask QueueAsync(AlertQueueItem item)
	{
		return _queue.Writer.WriteAsync(item);
	}

	public ValueTask<AlertQueueItem> DequeueAsync(CancellationToken cancellationToken)
	{
		return _queue.Reader.ReadAsync(cancellationToken);
	}
}
