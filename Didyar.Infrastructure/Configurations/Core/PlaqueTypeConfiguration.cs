using Didyar.Domain.Entities.Core;
using Didyar.Infrastructure.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Didyar.Infrastructure.Configurations.Core;

public class PlaqueTypeConfiguration : IEntityTypeConfiguration<PlaqueType>
{
	public void Configure(EntityTypeBuilder<PlaqueType> builder)
	{
		builder.ToTable(TableNamesConst.PlaqueType, SchemaNamesConst.Core);
	}
}
