using Didyar.Domain.Entities.Events;
using Didyar.Infrastructure.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Didyar.Infrastructure.Configurations.Events;

public class AlertDetailConfiguration : IEntityTypeConfiguration<AlertDetail>
{
	public void Configure(EntityTypeBuilder<AlertDetail> builder)
	{
		builder.ToTable(TableNamesConst.AlertDetail, SchemaNamesConst.Event);
	}
}
