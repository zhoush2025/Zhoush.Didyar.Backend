using Didyar.Domain.Entities.Core;
using Didyar.Infrastructure.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Didyar.Infrastructure.Configurations.Core;

public class GateConfiguration : IEntityTypeConfiguration<Gate>
{
	public void Configure(EntityTypeBuilder<Gate> builder)
	{
		builder.ToTable(TableNamesConst.Gate, SchemaNamesConst.Core);

		builder.HasMany(g => g.InputCameras)
		.WithMany(c => c.InputGates)
		.UsingEntity(j => j.ToTable("GateInputCameras"));

		builder.HasMany(g => g.OutputCameras)
		.WithMany(c => c.OutputGates)
		.UsingEntity(j => j.ToTable("GateOutputCameras"));
	}
}
