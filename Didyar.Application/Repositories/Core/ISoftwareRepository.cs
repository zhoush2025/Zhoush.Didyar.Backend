using Didyar.Domain.DTOs.Core.Gates;
using Didyar.Domain.DTOs.Core.Softwares;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.Entities.Core;

namespace Didyar.Application.Repositories.Core;

public interface ISoftwareRepository : IBaseRepository<Software>
{
	ValueTask<PaginationResponseDto<SoftwareListDto>> GetList(SoftwareListRequestDto model, Guid companyId);
	ValueTask<SoftwareDto> GetById(Guid softwareId);
	ValueTask<List<ItemListDto>> GetItemList(Guid companyId);
}
