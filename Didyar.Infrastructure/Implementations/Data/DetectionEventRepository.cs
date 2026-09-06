using Didyar.Application.Repositories.Data;
using Didyar.Domain.Entities.Data;
using Didyar.Infrastructure.Context;

namespace Didyar.Infrastructure.Implementations.Data;

public class DetectionEventRepository : BaseRepository<DetectionEvent>, IDetectionEventRepository
{
	private readonly DatabaseContext _context;
	public DetectionEventRepository(DatabaseContext context) : base(context)
	{
		_context = context;
	}
}
