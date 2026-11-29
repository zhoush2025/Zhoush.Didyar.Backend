using Didyar.Domain.DTOs.Shared;

namespace Didyar.Domain.DTOs.System.Departments;

public class DepartmentItemListDto : ItemListDto
{
	public Guid ParentId { get; set; }
}
