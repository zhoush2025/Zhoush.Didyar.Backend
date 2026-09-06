using Didyar.Domain.Enums;

namespace Didyar.Domain.Entities.Identity;

public class Menu : BaseEntity
{
	public Guid MenuId { get; set; }

	public Guid? ParentMenuId { get; set; }

	public required string Title { get; set; }

	public string? Icon { get; set; }

	public string? Link { get; set; }

	public int ViewOrder { get; set; }

	public PlatformType PlatformType { get; set; }


	public virtual List<MenuAction>? Actions { get; set; }
}
