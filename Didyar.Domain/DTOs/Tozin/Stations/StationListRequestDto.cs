using Didyar.Domain.DTOs.Shared;

namespace Didyar.Domain.DTOs.Tozin.Stations;

public class StationListRequestDto : PaginationRequestDto
{
	public string Filter { get; set; }
}
