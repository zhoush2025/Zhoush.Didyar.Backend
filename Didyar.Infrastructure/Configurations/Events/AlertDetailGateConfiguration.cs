using Didyar.Domain.Entities.Events;
using Didyar.Infrastructure.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Didyar.Infrastructure.Configurations.Events;

public class AlertDetailGateConfiguration : IEntityTypeConfiguration<AlertDetailGate>
{
	public void Configure(EntityTypeBuilder<AlertDetailGate> builder)
	{
		builder.ToTable(TableNamesConst.AlertDetailGate, SchemaNamesConst.Event);
	}
}
