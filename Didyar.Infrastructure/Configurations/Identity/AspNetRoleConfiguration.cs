using Didyar.Domain.Entities.Identity;
using Didyar.Infrastructure.Constants;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Didyar.Infrastructure.Configurations.Identity;

public class AspNetRoleConfiguration : IEntityTypeConfiguration<Role>
{
	public void Configure(EntityTypeBuilder<Role> builder)
	{
		builder.ToTable(TableNamesConst.AspNetRolesTable, SchemaNamesConst.Identity);

		builder.Property(r => r.CompanyId)
			   .IsRequired();

		builder.HasIndex(r => r.NormalizedName).IsUnique(false);

		builder.HasIndex(r => new { r.CompanyId, r.NormalizedName }).IsUnique();
	}
}