using Didyar.Application.Repositories.Events;
using Didyar.Domain.Entities.Events;
using Didyar.Infrastructure.Context;

namespace Didyar.Infrastructure.Implementations.Events;

public class AlertScheduleRepository : BaseRepository<AlertSchedule>, IAlertScheduleRepository
{
	private readonly DatabaseContext _context;
	public AlertScheduleRepository(DatabaseContext context) : base(context)
	{
		_context = context;
	}
}
