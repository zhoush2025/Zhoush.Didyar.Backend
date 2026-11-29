using Didyar.Domain.Entities.System;
using Didyar.Infrastructure.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Didyar.Infrastructure.Configurations.System;

public class DepartmentVehicleConfiguration : IEntityTypeConfiguration<DepartmentVehicle>
{
	public void Configure(EntityTypeBuilder<DepartmentVehicle> builder)
	{
		builder.ToTable(TableNamesConst.DepartmentVehicle, SchemaNamesConst.System);
	}
}

