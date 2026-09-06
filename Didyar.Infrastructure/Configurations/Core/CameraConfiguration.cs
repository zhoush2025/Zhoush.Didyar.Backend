using Didyar.Domain.Entities.Core;
using Didyar.Infrastructure.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Didyar.Infrastructure.Configurations.Core;

public class CameraConfiguration : IEntityTypeConfiguration<Camera>
{
	public void Configure(EntityTypeBuilder<Camera> builder)
	{
		builder.ToTable(TableNamesConst.Camera, SchemaNamesConst.Core);
	}
}
