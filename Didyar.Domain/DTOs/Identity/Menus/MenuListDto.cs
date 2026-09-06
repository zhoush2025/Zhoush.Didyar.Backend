namespace Didyar.Domain.DTOs.Identity.Menus;

public class MenuListDto
{
	public Guid MenuId { get; set; }

	public Guid? ParentMenuId { get; set; }

	public required string Title { get; set; }
}
