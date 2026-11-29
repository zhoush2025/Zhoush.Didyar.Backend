using Didyar.Domain.Entities.System;
using Didyar.Infrastructure.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Didyar.Infrastructure.Configurations.System;

public class SmsSystemVariableConfiguration : IEntityTypeConfiguration<SmsSystemVariable>
{
	public void Configure(EntityTypeBuilder<SmsSystemVariable> builder)
	{
		builder.ToTable(TableNamesConst.SmsSystemVariable, SchemaNamesConst.System);

		builder.HasKey(x => x.SmsSystemVariableId);

		builder.Property(x => x.VariableName)
			.IsRequired()
			.HasMaxLength(100);

		builder.Property(x => x.DisplayName)
			.IsRequired()
			.HasMaxLength(200);

		builder.Property(x => x.Description)
			.HasMaxLength(500);

		builder.HasIndex(x => x.VariableName)
			.IsUnique();

		builder.HasData(
			new SmsSystemVariable
			{
				SmsSystemVariableId = Guid.Parse("a1000000-0000-0000-0000-000000000001"),
				VariableName = "PLAQUE",
				DisplayName = "پلاک خودرو",
				Description = "شماره پلاک شناسایی شده"
			},
			new SmsSystemVariable
			{
				SmsSystemVariableId = Guid.Parse("a1000000-0000-0000-0000-000000000002"),
				VariableName = "DATE",
				DisplayName = "تاریخ رویداد",
				Description = "تاریخ وقوع رویداد"
			},
			new SmsSystemVariable
			{
				SmsSystemVariableId = Guid.Parse("a1000000-0000-0000-0000-000000000003"),
				VariableName = "TIME",
				DisplayName = "ساعت رویداد",
				Description = "زمان وقوع رویداد"
			},
			new SmsSystemVariable
			{
				SmsSystemVariableId = Guid.Parse("a1000000-0000-0000-0000-000000000004"),
				VariableName = "CAMERA",
				DisplayName = "نام دوربین",
				Description = "نام دوربین ثبت کننده رویداد"
			},
			new SmsSystemVariable
			{
				SmsSystemVariableId = Guid.Parse("a1000000-0000-0000-0000-000000000005"),
				VariableName = "GATE",
				DisplayName = "نام درب",
				Description = "نام درب یا ورودی"
			},
			new SmsSystemVariable
			{
				SmsSystemVariableId = Guid.Parse("a1000000-0000-0000-0000-000000000006"),
				VariableName = "PERSON",
				DisplayName = "نام شخص",
				Description = "نام فرد شناسایی شده"
			},
			new SmsSystemVariable
			{
				SmsSystemVariableId = Guid.Parse("a1000000-0000-0000-0000-000000000007"),
				VariableName = "COMPANY",
				DisplayName = "نام شرکت",
				Description = "نام شرکت مربوطه"
			}
		);
	}
}