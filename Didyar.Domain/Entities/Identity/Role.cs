using Microsoft.AspNetCore.Identity;

namespace Didyar.Domain.Entities.Identity;

public class Role : IdentityRole<Guid>
{
	public Guid CompanyId { get; set; }

	public DateTime? InsertDateTime { get; set; }

	public DateTime? UpdateDateTime { get; set; }

	public bool IsDeleted { get; set; }

	public DateTime? DeleteDateTime { get; set; }

	public virtual ICollection<RolePermission> RolePermissions { get; set; }
}
