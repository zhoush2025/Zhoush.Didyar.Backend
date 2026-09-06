using Didyar.Infrastructure.Constants;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Didyar.Infrastructure.Configurations.Identity;

public class AspNetUserLoginConfiguration : IEntityTypeConfiguration<IdentityUserLogin<Guid>>
{
	public void Configure(EntityTypeBuilder<IdentityUserLogin<Guid>> builder)
	{
		builder.ToTable(TableNamesConst.AspNetUserLoginsTable, SchemaNamesConst.Identity);
	}
}