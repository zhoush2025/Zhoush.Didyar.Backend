using Didyar.Domain.Entities.Data;
using Didyar.Infrastructure.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Didyar.Infrastructure.Configurations.Data;

public class FaceRecognitionConfiguration : IEntityTypeConfiguration<FaceRecognition>
{
	public void Configure(EntityTypeBuilder<FaceRecognition> builder)
	{
		builder.ToTable(TableNamesConst.FaceRecognition, SchemaNamesConst.Data);
	}
}
