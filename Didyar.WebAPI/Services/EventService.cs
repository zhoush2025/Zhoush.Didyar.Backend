using System.Threading.Channels;

namespace Didyar.WebAPI.Services;

public class EventService
{
	private readonly Channel<string> _channel =
		Channel.CreateUnbounded<string>();

	public async Task PublishAsync(object data)
	{
		var json = System.Text.Json.JsonSerializer.Serialize(data);
		await _channel.Writer.WriteAsync(json);
	}

	public IAsyncEnumerable<string> Subscribe(
		CancellationToken cancellationToken)
	{
		return _channel.Reader.ReadAllAsync(cancellationToken);
	}
}
