using Didyar.Domain.Entities.Data;
using Didyar.Infrastructure.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Didyar.Infrastructure.Configurations.Data;

public class PlaqueDetectionConfiguration : IEntityTypeConfiguration<PlaqueDetection>
{
	public void Configure(EntityTypeBuilder<PlaqueDetection> builder)
	{
		builder.ToTable(TableNamesConst.PlaqueDetection, SchemaNamesConst.Data);
	}
}
