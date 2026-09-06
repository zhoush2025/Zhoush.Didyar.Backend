using Didyar.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Didyar.Domain.Entities.Identity;

public class UserPermission
{
	[Key]
	public Guid UserPermissionId { get; set; }

	public Guid UserId { get; set; }

	public Guid ItemId { get; set; }

	public UserPermissionItemType ItemType { get; set; }


	[ForeignKey(nameof(UserId))]
	public virtual User User { get; set; }
}
