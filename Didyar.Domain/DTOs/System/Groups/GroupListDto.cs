namespace Didyar.Domain.DTOs.System.Groups;

public class GroupListDto
{
	public Guid GroupId { get; set; }

	public string Name { get; set; }

	public Guid? ParentGroupId { get; set; }
}
