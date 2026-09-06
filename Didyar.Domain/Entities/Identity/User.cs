using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace Didyar.Domain.Entities.Identity;

public class User : IdentityUser<Guid>
{
	public Guid CompanyId { get; set; }

	public string? RefreshToken { get; set; }

	public DateTime? RefreshTokenExpiryTime { get; set; }

	public DateTime? InsertDateTime { get; set; }

	public DateTime? UpdateDateTime { get; set; }

	public bool IsDeleted { get; set; }

	public DateTime? DeleteDateTime { get; set; }

	public Guid? PersonId { get; set; }


	public virtual Person? Person { get; set; }

	public virtual List<UserPermission> Permissions { get; set; }
}
