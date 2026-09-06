using Didyar.Application.Repositories.Events;
using Didyar.Domain.Entities.Events;
using Didyar.Infrastructure.Context;

namespace Didyar.Infrastructure.Implementations.Events;

public class AlertPersonRepository : BaseRepository<AlertPerson>, IAlertPersonRepository
{
	private readonly DatabaseContext _context;
	public AlertPersonRepository(DatabaseContext context) : base(context)
	{
		_context = context;
	}
}
