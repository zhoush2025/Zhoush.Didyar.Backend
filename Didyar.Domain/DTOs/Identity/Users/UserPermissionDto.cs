using Didyar.Domain.Enums;

namespace Didyar.Domain.DTOs.Identity.Users;

public class UserPermissionDto
{
	public Guid MenuId { get; set; }
	public Guid? ParentMenuId { get; set; }
	public string Title { get; set; }
	public string Icon { get; set; }
	public string Link { get; set; }
	internal string ActionsStr { get; set; }
	public List<MenuActionType> Actions
	{
		get
		{
			try
			{
				if (string.IsNullOrWhiteSpace(ActionsStr))
					return new List<MenuActionType>();

				return ActionsStr
					.Split(',', StringSplitOptions.RemoveEmptyEntries)
					.Select(s => Enum.TryParse<MenuActionType>(s.Trim(), true, out var value) ? value : (MenuActionType?)null)
					.Where(x => x.HasValue)
					.Select(x => x.Value)
					.ToList();
			}
			catch { return new List<MenuActionType>(); }
		}
	}
}
