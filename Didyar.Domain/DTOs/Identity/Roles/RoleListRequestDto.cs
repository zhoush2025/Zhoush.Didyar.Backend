using Didyar.Domain.DTOs.Shared;

namespace Didyar.Domain.DTOs.Identity.Roles;

public class RoleListRequestDto : PaginationRequestDto
{
	public string Filter { get; set; }
}
