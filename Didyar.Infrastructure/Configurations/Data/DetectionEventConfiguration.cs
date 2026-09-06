using Didyar.Domain.Entities.Data;
using Didyar.Infrastructure.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Didyar.Infrastructure.Configurations.Data;

public class DetectionEventConfiguration : IEntityTypeConfiguration<DetectionEvent>
{
	public void Configure(EntityTypeBuilder<DetectionEvent> builder)
	{
		builder.ToTable(TableNamesConst.DetectionEvent, SchemaNamesConst.Data);
	}
}
