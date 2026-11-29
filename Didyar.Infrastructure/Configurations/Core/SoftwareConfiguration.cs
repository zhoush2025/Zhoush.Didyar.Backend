using Didyar.Domain.Entities.Core;
using Didyar.Infrastructure.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Didyar.Infrastructure.Configurations.Core;

public class SoftwareConfiguration : IEntityTypeConfiguration<Software>
{
	public void Configure(EntityTypeBuilder<Software> builder)
	{
		builder.ToTable(TableNamesConst.Software, SchemaNamesConst.Core);
	}
}
