using Didyar.Domain.Entities.System;
using Didyar.Infrastructure.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Didyar.Infrastructure.Configurations.System;

public class DepartmentPersonConfiguration : IEntityTypeConfiguration<DepartmentPerson>
{
	public void Configure(EntityTypeBuilder<DepartmentPerson> builder)
	{
		builder.ToTable(TableNamesConst.DepartmentPerson, SchemaNamesConst.System);
	}
}

