using Didyar.Application.Repositories.Identitty;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.Entities.Identity;
using Didyar.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Didyar.Infrastructure.Implementations.Identity;

public class CompanyRepository : BaseRepository<Company>, ICompanyRepository
{
	private readonly DatabaseContext _context;
	public CompanyRepository(DatabaseContext context) : base(context)
	{
		_context = context;
	}

	public async ValueTask<List<ItemListDto>> GetItemList()
	{
		var result = await _context.Companies
			.Select(x => new ItemListDto()
			{
				Id = x.CompanyId,
				Text = x.Name
			}).ToListAsync();

		return result;
	}
}
