using Didyar.Domain.Entities.Identity;
using Didyar.Infrastructure.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Didyar.Infrastructure.Configurations.Identity;

public class MenuActionConfiguration : IEntityTypeConfiguration<MenuAction>
{
	public void Configure(EntityTypeBuilder<MenuAction> builder)
	{
		builder.ToTable(TableNamesConst.MenuAction, SchemaNamesConst.Identity);
	}
}
