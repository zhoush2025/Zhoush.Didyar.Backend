using Didyar.Application.Repositories.Core;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.Entities.Core;
using Didyar.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Didyar.Infrastructure.Implementations.Core;

public class PlaqueTypeRepository : BaseRepository<PlaqueType>, IPlaqueTypeRepository
{
	private readonly DatabaseContext _context;
	public PlaqueTypeRepository(DatabaseContext context) : base(context)
	{
		_context = context;
	}

	public async ValueTask<List<ItemListDto>> GetItemList()
	{
		var result = await _context.PlaqueTypes
			.OrderBy(x => x.Name)
			.Select(x => new ItemListDto()
			{
				Id = x.PlaqueTypeId,
				Text = x.Name,
			}).ToListAsync();

		return result;
	}
}
