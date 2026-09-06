using Didyar.Domain.DTOs.Shared;

namespace Didyar.Domain.DTOs.Core.Gates;

public class GateListRequestDto : PaginationRequestDto
{
	public string Filter { get; set; }
}
