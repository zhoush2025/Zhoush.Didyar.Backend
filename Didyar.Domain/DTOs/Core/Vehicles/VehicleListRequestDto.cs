using Didyar.Domain.DTOs.Shared;

namespace Didyar.Domain.DTOs.Core.Vehicles;

public class VehicleListRequestDto : PaginationRequestDto
{
	public string Filter { get; set; }
}
