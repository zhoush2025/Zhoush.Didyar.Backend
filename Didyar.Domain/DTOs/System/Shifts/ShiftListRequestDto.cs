using Didyar.Domain.DTOs.Shared;

namespace Didyar.Domain.DTOs.System.Shifts;

public class ShiftListRequestDto : PaginationRequestDto
{
	public string Filter { get; set; }
}
