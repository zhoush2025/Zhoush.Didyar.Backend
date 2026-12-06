using Didyar.Domain.Entities.Tozin;
using Didyar.Infrastructure.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Didyar.Infrastructure.Configurations.Tozin;

public class WeighingConfiguration : IEntityTypeConfiguration<Weighing>
{
	public void Configure(EntityTypeBuilder<Weighing> builder)
	{
		builder.ToTable(TableNamesConst.Weighing, SchemaNamesConst.Tozin);

		builder.HasKey(x => x.WeighingId);

		// شناسه را کلاینت می‌سازد
		builder.Property(x => x.WeighingId).ValueGeneratedNever();

		builder.Property(x => x.PlateP1).HasMaxLength(20);
		builder.Property(x => x.PlateP2).HasMaxLength(20);
		builder.Property(x => x.PlateP3).HasMaxLength(20);
		builder.Property(x => x.PlateP4).HasMaxLength(20);
		builder.Property(x => x.PlateKey).HasMaxLength(100);
		builder.Property(x => x.DriverName).HasMaxLength(200);
		builder.Property(x => x.DriverPhone).HasMaxLength(50);
		builder.Property(x => x.CompanyName).HasMaxLength(200);
		builder.Property(x => x.VehicleTypeTitle).HasMaxLength(200);
		builder.Property(x => x.ReceiptNumber).HasMaxLength(100);
		builder.Property(x => x.Serial).HasMaxLength(100);
		builder.Property(x => x.OperatorName).HasMaxLength(200);

		builder.Property(x => x.RowVersion).IsRowVersion();

		builder.HasIndex(x => new { x.CompanyId, x.ServerVersion });
		builder.HasIndex(x => new { x.CompanyId, x.RegisterDateTime });
		builder.HasIndex(x => new { x.CompanyId, x.PlateKey });
		builder.HasIndex(x => new { x.CompanyId, x.Status });

		builder.HasMany(x => x.Passes)
			.WithOne(x => x.Weighing)
			.HasForeignKey(x => x.WeighingId)
			.OnDelete(DeleteBehavior.Restrict);
	}
}