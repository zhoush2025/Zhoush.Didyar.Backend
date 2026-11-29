using Didyar.Domain.DTOs.Shared;

namespace Didyar.Domain.DTOs.Tozin.VehicleTypes;

public class VehicleTypeListRequestDto : PaginationRequestDto
{
	public string Filter { get; set; }
}
