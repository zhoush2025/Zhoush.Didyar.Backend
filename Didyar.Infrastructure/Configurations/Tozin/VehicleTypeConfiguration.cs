using Didyar.Domain.Entities.Tozin;
using Didyar.Infrastructure.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Didyar.Infrastructure.Configurations.Tozin;

public class VehicleTypeConfiguration : IEntityTypeConfiguration<VehicleType>
{
	public void Configure(EntityTypeBuilder<VehicleType> builder)
	{
		builder.ToTable(TableNamesConst.VehicleType, SchemaNamesConst.Tozin);
	}
}
