using Didyar.Domain.Enums;

namespace Didyar.Domain.DTOs.System.Groups;

public class GroupItemDto
{
	public GroupItemType ItemType { get; set; }

	public Guid ItemId { get; set; }
}
