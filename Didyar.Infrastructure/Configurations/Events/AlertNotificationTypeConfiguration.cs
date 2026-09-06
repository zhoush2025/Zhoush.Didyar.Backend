using Didyar.Domain.Entities.Events;
using Didyar.Infrastructure.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Didyar.Infrastructure.Configurations.Events;

public class AlertNotificationTypeConfiguration : IEntityTypeConfiguration<AlertNotificationType>
{
	public void Configure(EntityTypeBuilder<AlertNotificationType> builder)
	{
		builder.ToTable(TableNamesConst.AlertNotificationType, SchemaNamesConst.Event);
	}
}
