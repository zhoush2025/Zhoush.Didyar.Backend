using Didyar.Infrastructure.Constants;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Didyar.Infrastructure.Configurations.Identity;

public class AspNetUserTokenConfiguration : IEntityTypeConfiguration<IdentityUserToken<Guid>>
{
	public void Configure(EntityTypeBuilder<IdentityUserToken<Guid>> builder)
	{
		builder.ToTable(TableNamesConst.AspNetUserToeknsTable, SchemaNamesConst.Identity);
	}
}
