using Didyar.Application.Constants;
using Didyar.Domain.Entities.Identity;
using Didyar.Infrastructure.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Didyar.Infrastructure.Configurations.Identity;

public class SettingConfiguration : IEntityTypeConfiguration<Setting>
{
	public void Configure(EntityTypeBuilder<Setting> builder)
	{
		builder.ToTable(TableNamesConst.Setting, SchemaNamesConst.Identity);

		builder.HasData(new Setting()
		{
			CompanyId = null,
			InsertDateTime = DateTime.Parse("2026-11-09 00:00:00"),
			IsDeleted = false,
			DeleteDateTime = null,
			Key = SettingKeys.MaxImageUploadSizeInKB,
			Value = "200",
			SettingId = Guid.Parse("7C3172F9-A8FA-4936-A780-BA6B2D3DA62B"),
			UpdateDateTime = null
		});
	}
}
