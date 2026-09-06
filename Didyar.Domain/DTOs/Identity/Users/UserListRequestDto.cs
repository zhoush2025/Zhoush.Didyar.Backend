using Didyar.Domain.DTOs.Shared;

namespace Didyar.Domain.DTOs.Identity.Users;

public class UserListRequestDto : PaginationRequestDto
{
	public string Filter { get; set; }
}
