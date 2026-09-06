using Didyar.Domain.Entities.System;
using Didyar.Infrastructure.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Didyar.Infrastructure.Configurations.System;

public class GroupConfiguration : IEntityTypeConfiguration<Group>
{
	public void Configure(EntityTypeBuilder<Group> builder)
	{
		builder.ToTable(TableNamesConst.Group, SchemaNamesConst.System);

		builder.HasData(new List<Group>()
		{
			new Group()
			{
				GroupId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
				Name = "گروه ها",
				InsertDateTime = DateTime.Parse("2026-07-09 10:00:00"),
				IsDeleted = false,
				ParentGroupId = null,
			}
		});
	}
}
