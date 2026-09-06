using Didyar.Domain.Entities.Events;
using Didyar.Domain.Enums;
using Didyar.Infrastructure.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Didyar.Infrastructure.Configurations.Events;

public class AlertConfiguration : IEntityTypeConfiguration<Alert>
{
	public void Configure(EntityTypeBuilder<Alert> builder)
	{
		builder.ToTable(TableNamesConst.Alert, SchemaNamesConst.Event);

		builder.Property(x => x.ApplicationType)
			.HasDefaultValue(AlertApplicationType.PlaquDetection);
	}
}
