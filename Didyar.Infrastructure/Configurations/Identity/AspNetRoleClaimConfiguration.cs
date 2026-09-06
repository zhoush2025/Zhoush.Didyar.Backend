using Didyar.Infrastructure.Constants;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Didyar.Infrastructure.Configurations.Identity;

public class AspNetRoleClaimConfiguration : IEntityTypeConfiguration<IdentityRoleClaim<Guid>>
{
	public void Configure(EntityTypeBuilder<IdentityRoleClaim<Guid>> builder)
	{
		builder.ToTable(TableNamesConst.AspNetRoleClaimsTable, SchemaNamesConst.Identity);
	}
}
