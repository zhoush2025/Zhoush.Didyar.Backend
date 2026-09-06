using Didyar.Infrastructure.Constants;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Didyar.Infrastructure.Configurations.Identity;

public class AspNetUserClaimConfiguration : IEntityTypeConfiguration<IdentityUserClaim<Guid>>
{
	public void Configure(EntityTypeBuilder<IdentityUserClaim<Guid>> builder)
	{
		builder.ToTable(TableNamesConst.AspNetUserClaimsTable, SchemaNamesConst.Identity);
	}
}
