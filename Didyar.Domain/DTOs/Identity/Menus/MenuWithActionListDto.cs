using Didyar.Domain.Enums;

namespace Didyar.Domain.DTOs.Identity.Menus;

public class MenuWithActionListDto : MenuListDto
{
	public RolePermissionItemType ItemType { get; set; }
}
