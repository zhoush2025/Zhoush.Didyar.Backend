using Didyar.Application.Repositories.Events;
using Didyar.Domain.Entities.Events;
using Didyar.Infrastructure.Context;

namespace Didyar.Infrastructure.Implementations.Events;

public class AlertNotificationTypeRepository : BaseRepository<AlertNotificationType>, IAlertNotificationTypeRepository
{
	private readonly DatabaseContext _context;
	public AlertNotificationTypeRepository(DatabaseContext context) : base(context)
	{
		_context = context;
	}
}
