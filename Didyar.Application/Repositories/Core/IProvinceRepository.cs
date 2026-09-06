using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.Entities.Core;

namespace Didyar.Application.Repositories.Core;

public interface IProvinceRepository : IBaseRepository<Province>
{
	ValueTask<List<ItemListDto>> GetItemList();
}
