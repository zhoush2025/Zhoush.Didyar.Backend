using Didyar.Domain.Entities.System;
using Didyar.Infrastructure.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Didyar.Infrastructure.Configurations.System;

public class ShiftScheduleConfiguration : IEntityTypeConfiguration<ShiftSchedule>
{
	public void Configure(EntityTypeBuilder<ShiftSchedule> builder)
	{
		builder.ToTable(TableNamesConst.ShiftSchedule, SchemaNamesConst.System);
	}
}
