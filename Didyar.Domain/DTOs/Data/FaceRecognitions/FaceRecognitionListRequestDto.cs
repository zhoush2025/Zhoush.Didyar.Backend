using Didyar.Domain.DTOs.Shared;

namespace Didyar.Domain.DTOs.Data.FaceRecognitions;

public class FaceRecognitionListRequestDto : PaginationRequestDto
{
	public List<Guid> PersonIds { get; set; }
	public string FromDate { get; set; }
	public string ToDate { get; set; }
	public List<Guid> GateIds { get; set; }
	public List<Guid> CameraIds { get; set; }
	public List<Guid> ShiftIds { get; set; }
	public List<Guid> DepartmentIds { get; set; }
	public int? FaceRecognitionConfidence { get; set; }
	public bool ShowOnlyUnknowns { get; set; }
	public bool ShowDeleted { get; set; } = false;
}
