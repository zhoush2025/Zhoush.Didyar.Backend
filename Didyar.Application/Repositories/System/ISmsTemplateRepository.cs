using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.DTOs.System.SmsTemplates;
using Didyar.Domain.Entities.System;

namespace Didyar.Application.Repositories.System;

public interface ISmsTemplateRepository : IBaseRepository<SmsTemplate>
{
	ValueTask<PaginationResponseDto<SmsTemplateListDto>> GetList(
		SmsTemplateListRequestDto model,
		Guid companyId);

	ValueTask<SmsTemplateDto?> GetById(Guid smsTemplateId, Guid companyId);

	ValueTask<List<ItemListDto>> GetItemList(Guid companyId);

	ValueTask<List<SmsTemplateVariableDto>> GetVariables();
}
