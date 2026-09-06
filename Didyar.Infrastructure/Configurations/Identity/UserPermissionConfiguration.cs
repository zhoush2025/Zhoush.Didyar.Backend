using Didyar.Domain.Entities.Identity;
using Didyar.Infrastructure.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Didyar.Infrastructure.Configurations.Identity;

public class UserPermissionConfiguration : IEntityTypeConfiguration<UserPermission>
{
	public void Configure(EntityTypeBuilder<UserPermission> builder)
	{
		builder.ToTable(TableNamesConst.UserPermission, SchemaNamesConst.Identity);
	}
}
