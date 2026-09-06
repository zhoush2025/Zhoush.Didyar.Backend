using Didyar.Application.Repositories.System;
using Didyar.Domain.Entities.System;
using Didyar.Infrastructure.Context;

namespace Didyar.Infrastructure.Implementations.System;

public class GroupItemRepository : BaseRepository<GroupItem>, IGroupItemRepository
{
	private readonly DatabaseContext _context;
	public GroupItemRepository(DatabaseContext context) : base(context)
	{
		_context = context;
	}
}
