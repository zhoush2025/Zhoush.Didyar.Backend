using Didyar.Domain.Entities.Events;
using Didyar.Infrastructure.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Didyar.Infrastructure.Configurations.Events;

public class AlertScheduleConfiguration : IEntityTypeConfiguration<AlertSchedule>
{
	public void Configure(EntityTypeBuilder<AlertSchedule> builder)
	{
		builder.ToTable(TableNamesConst.AlertSchedule, SchemaNamesConst.Event);
	}
}
