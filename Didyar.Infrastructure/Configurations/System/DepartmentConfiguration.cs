using Didyar.Domain.Entities.System;
using Didyar.Infrastructure.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Didyar.Infrastructure.Configurations.System;

public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
{
	public void Configure(EntityTypeBuilder<Department> builder)
	{
		builder.ToTable(TableNamesConst.Department, SchemaNamesConst.System);

		builder.HasData(new List<Department>()
		{
			new Department()
			{
				DepartmentId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
				Name = "واحد های سازمانی",
				InsertDateTime = DateTime.Parse("2026-07-09 10:00:00"),
				IsDeleted = false,
				ParentId = null,
			}
		});
	}
}
