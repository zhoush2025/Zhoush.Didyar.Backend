using Didyar.Domain.Entities.Core;
using Didyar.Infrastructure.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Didyar.Infrastructure.Configurations.Core;

public class CameraRegionConfiguration : IEntityTypeConfiguration<CameraRegion>
{
	public void Configure(EntityTypeBuilder<CameraRegion> builder)
	{
		builder.ToTable(TableNamesConst.CameraRegion, SchemaNamesConst.Core);
	}
}
