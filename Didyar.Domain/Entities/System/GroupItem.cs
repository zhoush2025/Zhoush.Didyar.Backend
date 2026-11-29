using Didyar.Domain.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Didyar.Domain.Entities.System;

public class GroupItem
{
	public Guid GroupItemId { get; set; }

	public Guid GroupId { get; set; }

	public GroupItemType ItemType { get; set; }

	public Guid ItemId { get; set; }


	[ForeignKey(nameof(GroupId))]
	public virtual Group Group { get; set; }
}
