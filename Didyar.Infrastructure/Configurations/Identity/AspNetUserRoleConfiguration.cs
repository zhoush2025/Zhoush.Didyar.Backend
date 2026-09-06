using Didyar.Infrastructure.Constants;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Didyar.Infrastructure.Configurations.Identity;

public class AspNetUserRoleConfiguration : IEntityTypeConfiguration<IdentityUserRole<Guid>>
{
	public void Configure(EntityTypeBuilder<IdentityUserRole<Guid>> builder)
	{
		builder.ToTable(TableNamesConst.AspNetUserRolesTable, SchemaNamesConst.Identity);
	}
}
