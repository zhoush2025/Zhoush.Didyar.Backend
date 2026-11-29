using Didyar.Domain.Entities.Data;
using Didyar.Infrastructure.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Didyar.Infrastructure.Configurations.Data;

public class CameraLogConfiguration : IEntityTypeConfiguration<CameraLog>
{
	public void Configure(EntityTypeBuilder<CameraLog> builder)
	{
		builder.ToTable(TableNamesConst.CameraLog, SchemaNamesConst.Data);
	}
}
