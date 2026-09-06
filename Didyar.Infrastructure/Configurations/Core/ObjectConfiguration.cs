using Didyar.Domain.Entities.Core;
using Didyar.Infrastructure.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Object = Didyar.Domain.Entities.Core.Object;

namespace Didyar.Infrastructure.Configurations.Core;

public class ObjectConfiguration : IEntityTypeConfiguration<Object>
{
	public void Configure(EntityTypeBuilder<Object> builder)
	{
		builder.ToTable(TableNamesConst.Object, SchemaNamesConst.Core);
	}
}
