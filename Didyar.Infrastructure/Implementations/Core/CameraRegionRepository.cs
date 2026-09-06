using Didyar.Application.Repositories.Core;
using Didyar.Domain.Entities.Core;
using Didyar.Infrastructure.Context;

namespace Didyar.Infrastructure.Implementations.Core;

public class CameraRegionRepository : BaseRepository<CameraRegion>, ICameraRegionRepository
{
	private readonly DatabaseContext _context;
	public CameraRegionRepository(DatabaseContext context) : base(context)
	{
		_context = context;
	}
}
