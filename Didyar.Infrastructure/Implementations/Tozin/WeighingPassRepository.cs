using Didyar.Application.Repositories.Tozin;
using Didyar.Domain.Entities.Tozin;
using Didyar.Infrastructure.Context;

namespace Didyar.Infrastructure.Implementations.Tozin;

public class WeighingPassRepository : BaseRepository<WeighingPass>, IWeighingPassRepository
{
	private readonly DatabaseContext _context;
	public WeighingPassRepository(DatabaseContext context) : base(context)
	{
		_context = context;
	}
}