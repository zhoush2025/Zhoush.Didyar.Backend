using Didyar.Application.Repositories.Identitty;
using Didyar.Domain.Entities.Identity;
using Didyar.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Didyar.Infrastructure.Implementations.Identity;

public class PersonPhotoRepository : BaseRepository<PersonPhoto>, IPersonPhotoRepository
{
	private readonly DatabaseContext _context;
	public PersonPhotoRepository(DatabaseContext context) : base(context)
	{
		_context = context;
	}

	public async ValueTask DeleteByPersonId(Guid personId)
	{
		await _context.PersonPhotos.Where(x => x.PersonId == personId).ExecuteDeleteAsync();
	}
}
