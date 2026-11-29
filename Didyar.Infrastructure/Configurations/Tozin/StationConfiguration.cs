using Didyar.Domain.Entities.Tozin;
using Didyar.Infrastructure.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Didyar.Infrastructure.Configurations.Tozin;

public class StationConfiguration : IEntityTypeConfiguration<Station>
{
	public void Configure(EntityTypeBuilder<Station> builder)
	{
		builder.ToTable(TableNamesConst.Station, SchemaNamesConst.Tozin);
	}
}
