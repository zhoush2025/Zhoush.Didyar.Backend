using Didyar.Domain.Entities.Tozin;
using Didyar.Infrastructure.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Didyar.Infrastructure.Configurations.Tozin;

public class WeighingPassConfiguration : IEntityTypeConfiguration<WeighingPass>
{
	public void Configure(EntityTypeBuilder<WeighingPass> builder)
	{
		builder.ToTable(TableNamesConst.WeighingPass, SchemaNamesConst.Tozin);

		builder.HasKey(x => x.WeighingPassId);

		builder.Property(x => x.WeighingPassId).ValueGeneratedNever();

		builder.Property(x => x.WeightKg).HasPrecision(18, 3);
		builder.Property(x => x.CargoTypeText).HasMaxLength(200);
		builder.Property(x => x.StationName).HasMaxLength(200);
		builder.Property(x => x.OperatorName).HasMaxLength(200);
		builder.Property(x => x.ImageAddress).HasMaxLength(500);

		// Sequence عمداً unique نیست چون هنگام شماره‌گذاری مجدد موقتاً تکراری می‌شود
		builder.HasIndex(x => new { x.WeighingId, x.Sequence });
	}
}