using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.DTOs.Tozin.Weighings;
using Didyar.Domain.Entities.Tozin;

namespace Didyar.Application.Repositories.Tozin;

public interface IWeighingRepository : IBaseRepository<Weighing>
{
	ValueTask<WeighingSyncResult> Sync(WeighingSyncItem item, Guid deviceId, Guid companyId, Guid userId);

	ValueTask<GetWeighingChangesResponse> GetChanges(GetWeighingChangesRequest model, Guid companyId);

	ValueTask<PaginationResponseDto<WeighingDto>> GetList(WeighingListRequestDto model, Guid companyId);

	ValueTask<WeighingDto?> GetById(Guid weighingId, Guid companyId);

	ValueTask<List<WeighingSummaryRow>> GetSummary(WeighingSummaryRequestDto model, Guid companyId);

	ValueTask<ReceiptNumberRangeDto> ReserveReceiptNumbers(int count, Guid companyId);
}