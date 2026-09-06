using Didyar.Domain.DTOs.Shared;

namespace Didyar.Domain.DTOs.Identity.Persons;

public class PersonListRequestDto : PaginationRequestDto
{
	public string Filter { get; set; }
}
