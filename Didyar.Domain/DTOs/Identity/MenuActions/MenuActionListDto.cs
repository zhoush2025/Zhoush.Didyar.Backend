using Didyar.Domain.Enums;

namespace Didyar.Domain.DTOs.Identity.MenuActions;

public class MenuActionListDto
{
	public Guid MenuActionId { get; set; }

	public MenuActionType ActionType { get; set; }

	public string ActionTypeValue { get; set; }
}
