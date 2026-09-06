using Didyar.Application.Repositories.System;
using Didyar.Domain.Entities.System;
using Didyar.Infrastructure.Context;

namespace Didyar.Infrastructure.Implementations.System;

public class DepartmentPersonRepository : BaseRepository<DepartmentPerson>, IDepartmentPersonRepository
{
	private readonly DatabaseContext _context;
	public DepartmentPersonRepository(DatabaseContext context) : base(context)
	{
		_context = context;
	}
}
