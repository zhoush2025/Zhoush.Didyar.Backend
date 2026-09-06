using Didyar.Domain.Entities.System;
using Didyar.Infrastructure.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Didyar.Infrastructure.Configurations.System;

public class BasicDataTypeConfiguration : IEntityTypeConfiguration<BasicDataType>
{
	public void Configure(EntityTypeBuilder<BasicDataType> builder)
	{
		builder.ToTable(TableNamesConst.BasicDataType, SchemaNamesConst.System);

		builder.HasData(new List<BasicDataType>()
		{
			new BasicDataType()
			{
				BasicDataTypeId = Guid.Parse("CDA94398-8FF5-4173-8DB0-AFF80D919DE5"),
				Code = "VehicleType",
				Title = "نوع خودرو"
			}
		});
	}
}
