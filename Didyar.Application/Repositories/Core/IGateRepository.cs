using Didyar.Domain.DTOs.Core.Cameras;
using Didyar.Domain.DTOs.Core.Gates;
using Didyar.Domain.DTOs.Data.Monitoing;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.Entities.Core;

namespace Didyar.Application.Repositories.Core;

public interface IGateRepository : IBaseRepository<Gate>
{
	ValueTask<PaginationResponseDto<GateListDto>> GetList(GateListRequestDto model, Guid companyId);

	ValueTask<GateDto> GetById(Guid gateId);

	ValueTask<List<ItemListDto>> GetItemList(Guid companyId);

	void AttachRange(ICollection<Camera> cameras);

	ValueTask<List<GetMonitoringGateListDto>> GetMonitoringGateLists(Guid companyId);
}
