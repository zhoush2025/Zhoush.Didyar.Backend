using Didyar.Application.Repositories.Events;
using Didyar.Domain.Entities.Events;
using Didyar.Infrastructure.Context;

namespace Didyar.Infrastructure.Implementations.Events;

public class AlertDetailRepository : BaseRepository<AlertDetail>, IAlertDetailRepository
{
	private readonly DatabaseContext _context;
	public AlertDetailRepository(DatabaseContext context) : base(context)
	{
		_context = context;
	}
}
