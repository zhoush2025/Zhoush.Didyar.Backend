using Didyar.Domain.Entities.Data;

namespace Didyar.Application.Services.Interfaces;

public interface ISignalRService
{
	ValueTask SendEvents(List<Guid> personIds, DetectionEvent detectionEvent);
}
