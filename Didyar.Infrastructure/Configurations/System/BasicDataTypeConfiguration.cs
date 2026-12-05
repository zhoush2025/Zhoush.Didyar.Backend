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

		builder.HasData(new List<BasicDataType>()
		{
			new BasicDataType()
			{
				BasicDataTypeId = Guid.Parse("7c7281bc-bda9-4296-8f05-1fbaaf18bfb0"),
				Code = "TozinCompany",
				Title = "شرکت های مورد استفاده در توزین"
			}
		});

		builder.HasData(new List<BasicDataType>()
		{
			new BasicDataType()
			{
				BasicDataTypeId = Guid.Parse("21248e9d-bbe8-4bde-9306-6806784cef15"),
				Code = "CargoType",
				Title = "نوع بار"
			}
		});
	}
}
