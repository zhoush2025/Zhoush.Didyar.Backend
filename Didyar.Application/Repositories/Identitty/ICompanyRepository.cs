using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.Entities.Identity;

namespace Didyar.Application.Repositories.Identitty;

public interface ICompanyRepository : IBaseRepository<Company>
{
	ValueTask<List<ItemListDto>> GetItemList();
}
