using Didyar.Domain.DTOs.Data.FaceRecognitions;
using Didyar.Domain.DTOs.Events.Alerts;
using Didyar.Domain.DTOs.Reports.FaceRecognition;
using Didyar.Domain.DTOs.Shared;
using Didyar.Domain.Entities.Data;

namespace Didyar.Application.Repositories.Data;

public interface IFaceRecognitionRepository : IBaseRepository<FaceRecognition>
{
	ValueTask<bool> CheckDuplicate(Guid cameraId, DateTime dateTime, Guid? personId, float? similarityConfidence);
	ValueTask<PaginationResponseDto<FaceRecognitionListDto>> GetList(FaceRecognitionListRequestDto model, Guid companyId);
	ValueTask<List<FaceRecognitionListDto>> GetPersonActivity(PersonActivityRequestDto model);
	ValueTask<Tuple<int, List<PersonnelMovementDto>>> GetPersonnelMovements(GetPersonnelMovementRequestDto model, Guid companyId);
	ValueTask<FaceRecognitionDashboardDto> GetDashboardData(Guid companyId, DateTime startDate, DateTime endDate);
	ValueTask SendDetectedFaceEvents(AlertQueueItem model);
}
