using Didyar.Domain.Entities.Identity;
using Didyar.Infrastructure.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Didyar.Infrastructure.Configurations.Identity;

public class SettingConfiguration : IEntityTypeConfiguration<Setting>
{
	public void Configure(EntityTypeBuilder<Setting> builder)
	{
		builder.ToTable(TableNamesConst.Setting, SchemaNamesConst.Identity);
	}
}
