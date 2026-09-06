using Didyar.Domain.Entities.Core;
using Didyar.Infrastructure.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Didyar.Infrastructure.Configurations.Core;

public class ProvincePlaqueCodeConfiguration : IEntityTypeConfiguration<ProvincePlaqueCode>
{
	public void Configure(EntityTypeBuilder<ProvincePlaqueCode> builder)
	{
		builder.ToTable(TableNamesConst.ProvincePlaqueCode, SchemaNamesConst.Core);
	}
}
