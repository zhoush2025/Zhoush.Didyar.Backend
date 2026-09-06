using Didyar.Domain.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Didyar.Domain.Entities.Identity;

public class MenuAction
{
	public Guid MenuActionId { get; set; }

	public Guid MenuId { get; set; }

	public required MenuActionType ActionType { get; set; }


	[ForeignKey(nameof(MenuId))]
	public virtual Menu Menu { get; set; }
}
