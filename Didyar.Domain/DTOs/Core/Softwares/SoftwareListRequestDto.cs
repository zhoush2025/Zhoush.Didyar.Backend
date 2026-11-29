using Didyar.Domain.DTOs.Shared;

namespace Didyar.Domain.DTOs.Core.Softwares;

public class SoftwareListRequestDto : PaginationRequestDto
{
	public string? Filter { get; set; }
}
