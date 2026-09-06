using Didyar.Domain.Entities.Identity;
using Didyar.Infrastructure.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Didyar.Infrastructure.Configurations.Identity;

public class MenuConfiguration : IEntityTypeConfiguration<Menu>
{
	public void Configure(EntityTypeBuilder<Menu> builder)
	{
		builder.ToTable(TableNamesConst.Menu, SchemaNamesConst.Identity);
	}
}
