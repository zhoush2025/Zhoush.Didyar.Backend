using Didyar.Domain.Entities.System;
using Didyar.Infrastructure.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Didyar.Infrastructure.Configurations.System;

public class SmsTemplateParameterConfiguration : IEntityTypeConfiguration<SmsTemplateParameter>
{
	public void Configure(EntityTypeBuilder<SmsTemplateParameter> builder)
	{
		builder.ToTable(TableNamesConst.SmsTemplateParameter, SchemaNamesConst.System);

		builder.HasKey(x => x.SmsTemplateParameterId);

		builder.HasOne(x => x.SmsTemplate)
			.WithMany(x => x.Parameters)
			.HasForeignKey(x => x.SmsTemplateId)
			.OnDelete(DeleteBehavior.Cascade);

		builder.HasOne(x => x.SmsSystemVariable)
			.WithMany(x => x.Templates)
			.HasForeignKey(x => x.SmsSystemVariableId)
			.OnDelete(DeleteBehavior.Restrict);

		builder.HasIndex(x => new
		{
			x.SmsTemplateId,
			x.SmsSystemVariableId
		}).IsUnique();
	}
}