using Didyar.Domain.Entities.System;
using Didyar.Infrastructure.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Didyar.Infrastructure.Configurations.System;

public class SmsTemplateConfiguration : IEntityTypeConfiguration<SmsTemplate>
{
	public void Configure(EntityTypeBuilder<SmsTemplate> builder)
	{
		builder.ToTable(TableNamesConst.SmsTemplate, SchemaNamesConst.System);

		builder.HasKey(x => x.SmsTemplateId);

		builder.Property(x => x.Title)
			.IsRequired()
			.HasMaxLength(200);

		builder.Property(x => x.TemplateId)
			.IsRequired();

		builder.Property(x => x.Website)
			.HasMaxLength(300);

		builder.Property(x => x.MessageBody)
			.IsRequired();

		builder.HasMany(x => x.Parameters)
			.WithOne(x => x.SmsTemplate)
			.HasForeignKey(x => x.SmsTemplateId)
			.OnDelete(DeleteBehavior.Cascade);

		builder.HasMany(x => x.Alerts)
			.WithOne(x => x.SmsTemplate)
			.HasForeignKey(x => x.SmsTemplateId)
			.OnDelete(DeleteBehavior.SetNull);
	}
}