using Didyar.Domain.DTOs.Shared;

namespace Didyar.Domain.DTOs.Data.TrackPersons;

public class TrackPersonReportRequestDto : PaginationRequestDto
{
	public string FromDate { get; set; }
	public string ToDate { get; set; }
	public List<Guid> PersonIds { get; set; }
	public List<Guid> AreaIds { get; set; }
	public TrackPersonReportType Type { get; set; }
	public int? SimilarityThreshold { get; set; }
}

public enum TrackPersonReportType
{
	EnterExit = 0,
	Enter = 1,
	Exit = 2
}
