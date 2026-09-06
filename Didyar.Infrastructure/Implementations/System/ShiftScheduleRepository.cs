using Didyar.Application.Repositories.System;
using Didyar.Domain.Entities.System;
using Didyar.Infrastructure.Context;

namespace Didyar.Infrastructure.Implementations.System;

public class ShiftScheduleRepository : BaseRepository<ShiftSchedule>, IShiftScheduleRepository
{
	private readonly DatabaseContext _context;
	public ShiftScheduleRepository(DatabaseContext context) : base(context)
	{
		_context = context;
	}
}
