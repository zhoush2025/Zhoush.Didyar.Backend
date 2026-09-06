using Didyar.Application.Repositories.Events;
using Didyar.Domain.Entities.Events;
using Didyar.Infrastructure.Context;

namespace Didyar.Infrastructure.Implementations.Events;

public class AlertDetailGateRepository : BaseRepository<AlertDetailGate>, IAlertDetailGateRepository
{
	private readonly DatabaseContext _context;
	public AlertDetailGateRepository(DatabaseContext context) : base(context)
	{
		_context = context;
	}
}
