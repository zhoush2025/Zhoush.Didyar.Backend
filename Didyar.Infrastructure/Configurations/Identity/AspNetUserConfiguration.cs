using Didyar.Domain.Entities.Identity;
using Didyar.Infrastructure.Constants;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Didyar.Infrastructure.Configurations.Identity;

public class AspNetUserConfiguration : IEntityTypeConfiguration<User>
{
	public void Configure(EntityTypeBuilder<User> builder)
	{
		builder.ToTable(TableNamesConst.AspNetUsersTable, SchemaNamesConst.Identity);

		builder.HasQueryFilter(x => x.IsDeleted == false);

		builder.HasOne(u => u.Person)
			.WithOne(p => p.User)
			.HasForeignKey<User>(u => u.PersonId)
			.IsRequired(false);
	}
}
