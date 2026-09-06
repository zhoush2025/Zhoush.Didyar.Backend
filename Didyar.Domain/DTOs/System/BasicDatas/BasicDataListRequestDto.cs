using Didyar.Domain.DTOs.Shared;

namespace Didyar.Domain.DTOs.System.BasicDatas;

public class BasicDataListRequestDto : PaginationRequestDto
{
	public required string GroupKey { get; set; }

	public string? Filter { get; set; }
}
