using Didyar.Application.Repositories.System;
using Didyar.Domain.Entities.System;
using Didyar.Infrastructure.Context;

namespace Didyar.Infrastructure.Implementations.System;

public class DepartmentGateRepository : BaseRepository<DepartmentGate>, IDepartmentGateRepository
{
	private readonly DatabaseContext _context;
	public DepartmentGateRepository(DatabaseContext context) : base(context)
	{
		_context = context;
	}
}
