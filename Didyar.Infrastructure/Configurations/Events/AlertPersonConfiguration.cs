using Didyar.Domain.Entities.Events;
using Didyar.Infrastructure.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Didyar.Infrastructure.Configurations.Events;

public class AlertPersonConfiguration : IEntityTypeConfiguration<AlertPerson>
{
	public void Configure(EntityTypeBuilder<AlertPerson> builder)
	{
		builder.ToTable(TableNamesConst.AlertPerson, SchemaNamesConst.Event);
	}
}
