using Didyar.Domain.Entities.System;
using Didyar.Infrastructure.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Didyar.Infrastructure.Configurations.System;

public class DepartmentGateConfiguration : IEntityTypeConfiguration<DepartmentGate>
{
	public void Configure(EntityTypeBuilder<DepartmentGate> builder)
	{
		builder.ToTable(TableNamesConst.DepartmentGate, SchemaNamesConst.System);
	}
}
