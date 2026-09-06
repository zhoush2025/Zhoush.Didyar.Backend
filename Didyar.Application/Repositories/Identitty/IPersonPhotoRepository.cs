using Didyar.Domain.Entities.Identity;

namespace Didyar.Application.Repositories.Identitty;

public interface IPersonPhotoRepository : IBaseRepository<PersonPhoto>
{
	ValueTask DeleteByPersonId(Guid personId);
}
