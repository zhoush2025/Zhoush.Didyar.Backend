using Didyar.Domain.Entities.Module;
using Didyar.Infrastructure.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Didyar.Infrastructure.Configurations.Module;

public class PlaqueConfiguration : IEntityTypeConfiguration<Plaque>
{
	public void Configure(EntityTypeBuilder<Plaque> builder)
	{
		builder.ToTable(TableNamesConst.Plaque, SchemaNamesConst.Module);
	}
}
