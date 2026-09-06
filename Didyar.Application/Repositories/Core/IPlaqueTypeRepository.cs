using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.Entities.Core;

namespace Didyar.Application.Repositories.Core;

public interface IPlaqueTypeRepository : IBaseRepository<PlaqueType>
{
	ValueTask<List<ItemListDto>> GetItemList();
}
