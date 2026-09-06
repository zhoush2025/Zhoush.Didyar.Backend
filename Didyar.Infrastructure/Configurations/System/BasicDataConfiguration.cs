using Didyar.Domain.Entities.System;
using Didyar.Infrastructure.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Didyar.Infrastructure.Configurations.System;

public class BasicDataConfiguration : IEntityTypeConfiguration<BasicData>
{
	public void Configure(EntityTypeBuilder<BasicData> builder)
	{
		builder.ToTable(TableNamesConst.BasicData, SchemaNamesConst.System);

		var typeId = Guid.Parse("CDA94398-8FF5-4173-8DB0-AFF80D919DE5");

		builder.HasData(new List<BasicData>
		{
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0001"), BasicDataTypeId = typeId, Text = "پراید", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0002"), BasicDataTypeId = typeId, Text = "تیبا", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0003"), BasicDataTypeId = typeId, Text = "ساینا", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0004"), BasicDataTypeId = typeId, Text = "کوییک", CompanyId = null },

			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0005"), BasicDataTypeId = typeId, Text = "پیکان", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0006"), BasicDataTypeId = typeId, Text = "سمند", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0007"), BasicDataTypeId = typeId, Text = "سورن", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0008"), BasicDataTypeId = typeId, Text = "دنا", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0009"), BasicDataTypeId = typeId, Text = "رانا", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0010"), BasicDataTypeId = typeId, Text = "پژو 206", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0011"), BasicDataTypeId = typeId, Text = "پژو 207", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0012"), BasicDataTypeId = typeId, Text = "پژو 405", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0013"), BasicDataTypeId = typeId, Text = "پژو پارس", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0014"), BasicDataTypeId = typeId, Text = "تارا", CompanyId = null },

			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0015"), BasicDataTypeId = typeId, Text = "ال 90", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0016"), BasicDataTypeId = typeId, Text = "ساندرو", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0017"), BasicDataTypeId = typeId, Text = "مگان", CompanyId = null },

			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0018"), BasicDataTypeId = typeId, Text = "ریو", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0019"), BasicDataTypeId = typeId, Text = "سراتو", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0020"), BasicDataTypeId = typeId, Text = "شاهین", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0021"), BasicDataTypeId = typeId, Text = "اطلس", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0022"), BasicDataTypeId = typeId, Text = "سهند", CompanyId = null },

			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0023"), BasicDataTypeId = typeId, Text = "هایما", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0024"), BasicDataTypeId = typeId, Text = "جک", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0025"), BasicDataTypeId = typeId, Text = "کی ام سی", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0026"), BasicDataTypeId = typeId, Text = "چری", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0027"), BasicDataTypeId = typeId, Text = "فونیکس", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0028"), BasicDataTypeId = typeId, Text = "ام وی ام", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0029"), BasicDataTypeId = typeId, Text = "لاماری", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0030"), BasicDataTypeId = typeId, Text = "فیدلیتی", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0031"), BasicDataTypeId = typeId, Text = "دیگنیتی", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0032"), BasicDataTypeId = typeId, Text = "ریسپکت", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0033"), BasicDataTypeId = typeId, Text = "آریزو", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0034"), BasicDataTypeId = typeId, Text = "تیگو", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0035"), BasicDataTypeId = typeId, Text = "X22", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0036"), BasicDataTypeId = typeId, Text = "X33", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0037"), BasicDataTypeId = typeId, Text = "X55", CompanyId = null },

			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0038"), BasicDataTypeId = typeId, Text = "تویوتا", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0039"), BasicDataTypeId = typeId, Text = "هیوندای", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0040"), BasicDataTypeId = typeId, Text = "کیا", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0041"), BasicDataTypeId = typeId, Text = "نیسان", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0042"), BasicDataTypeId = typeId, Text = "مزدا", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0043"), BasicDataTypeId = typeId, Text = "سوزوکی", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0044"), BasicDataTypeId = typeId, Text = "رنو", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0045"), BasicDataTypeId = typeId, Text = "فولکس واگن", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0046"), BasicDataTypeId = typeId, Text = "بنز", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0047"), BasicDataTypeId = typeId, Text = "بی ام و", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0048"), BasicDataTypeId = typeId, Text = "لکسوس", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0049"), BasicDataTypeId = typeId, Text = "پورشه", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0050"), BasicDataTypeId = typeId, Text = "ولوو", CompanyId = null },

			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0051"), BasicDataTypeId = typeId, Text = "وانت", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0052"), BasicDataTypeId = typeId, Text = "کامیون", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0053"), BasicDataTypeId = typeId, Text = "کامیونت", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0054"), BasicDataTypeId = typeId, Text = "اتوبوس", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0055"), BasicDataTypeId = typeId, Text = "مینی بوس", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0056"), BasicDataTypeId = typeId, Text = "کشنده", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0057"), BasicDataTypeId = typeId, Text = "موتورسیکلت", CompanyId = null },
			new() { BasicDataId = Guid.Parse("A4E5D5A1-7D79-47F8-B9B2-0B6D2A6A0058"), BasicDataTypeId = typeId, Text = "تراکتور", CompanyId = null }
		});
	}
}
