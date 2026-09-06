using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.DTOs.System.Shifts;
using Didyar.Domain.Entities.System;

namespace Didyar.Application.Repositories.System;

public interface IShiftRepository : IBaseRepository<Shift>
{
	ValueTask<PaginationResponseDto<ShiftListDto>> GetList(ShiftListRequestDto model, Guid companyId);
	ValueTask<ShiftDto> GetById(Guid shiftId);
	ValueTask<List<ItemListDto>> GetItemList(Guid companyId);
}
