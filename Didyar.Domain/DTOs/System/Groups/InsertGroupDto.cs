namespace Didyar.Domain.DTOs.System.Groups;

public class InsertGroupDto
{
	public required string Name { get; set; }

	public Guid? ManagerPersonId { get; set; }

	public Guid? ParentGroupId { get; set; }

	public List<GroupItemDto> Items { get; set; }
}
