using Didyar.Domain.Enums;

namespace Didyar.Domain.DTOs.Identity.MenuActions;

public class InsertMenuActionDto
{
	public Guid MenuId { get; set; }

	public MenuActionType ActionType { get; set; }
}
