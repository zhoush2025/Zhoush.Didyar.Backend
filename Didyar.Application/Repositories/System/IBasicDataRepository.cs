using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.DTOs.System.BasicDatas;
using Didyar.Domain.Entities.System;

namespace Didyar.Application.Repositories.System;

public interface IBasicDataRepository : IBaseRepository<BasicData>
{
	ValueTask<Guid> GetBasicDataTypeId(string groupKey);
	ValueTask<PaginationResponseDto<BasicDataListDto>> GetList(BasicDataListRequestDto model, Guid companyId);
	ValueTask<BasicDataDto> GetById(Guid basicDataId);
	ValueTask<List<ItemListDto>> GetItemList(string groupKey);
}
