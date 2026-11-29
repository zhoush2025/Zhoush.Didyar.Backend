using Didyar.Application.Services.Interfaces;
using Didyar.Domain.Entities.Data;
using Didyar.WebAPI.Hubs;

namespace Didyar.WebAPI.Services;

public class SignalRService : ISignalRService
{
	private readonly DidyarHub _hub;

	public SignalRService(DidyarHub hub)
	{
		_hub = hub;
	}

	public async ValueTask SendEvents(List<Guid> personIds, DetectionEvent detectionEvent)
	{
		await _hub.OnNewEvents(personIds, detectionEvent);
	}
}
