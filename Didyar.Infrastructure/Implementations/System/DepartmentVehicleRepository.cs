using Didyar.Application.Repositories.System;
using Didyar.Domain.Entities.System;
using Didyar.Infrastructure.Context;

namespace Didyar.Infrastructure.Implementations.System;

public class DepartmentVehicleRepository : BaseRepository<DepartmentVehicle>, IDepartmentVehicleRepository
{
	private readonly DatabaseContext _context;
	public DepartmentVehicleRepository(DatabaseContext context) : base(context)
	{
		_context = context;
	}
}
