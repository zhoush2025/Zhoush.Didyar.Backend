using Didyar.Domain.DTOs.Core.Cameras;
using Didyar.Domain.DTOs.Events.Alerts;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.Entities.Events;

namespace Didyar.Application.Repositories.Events;

public interface IAlertRepository : IBaseRepository<Alert>
{
	ValueTask<PaginationResponseDto<AlertListDto>> GetList(AlertListRequestDto model, Guid companyId);
	ValueTask<List<ItemListDto>> GetItemList(Guid companyId, Guid userId);
	ValueTask<AlertDto> GetById(Guid alertId);
}