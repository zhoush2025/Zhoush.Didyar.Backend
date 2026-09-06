using Didyar.Application.Repositories.Core;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.Entities.Core;
using Didyar.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Didyar.Infrastructure.Implementations.Core;

public class ProvinceRepository : BaseRepository<Province>, IProvinceRepository
{
	private readonly DatabaseContext _context;
	public ProvinceRepository(DatabaseContext context) : base(context)
	{
		_context = context;
	}

	public async ValueTask<List<ItemListDto>> GetItemList()
	{
		var result = await _context.Provinces
			.OrderBy(x => x.Name)
			.Select(x => new ItemListDto()
			{
				Id = x.ProvinceId,
				Text = x.Name,
			}).ToListAsync();

		return result;
	}
}
