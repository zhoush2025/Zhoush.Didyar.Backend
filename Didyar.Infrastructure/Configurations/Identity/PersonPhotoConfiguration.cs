using Didyar.Domain.Entities.Identity;
using Didyar.Infrastructure.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Didyar.Infrastructure.Configurations.Identity;

public class PersonPhotoConfiguration : IEntityTypeConfiguration<PersonPhoto>
{
	public void Configure(EntityTypeBuilder<PersonPhoto> builder)
	{
		builder.ToTable(TableNamesConst.PersonPhoto, SchemaNamesConst.Identity);
	}
}

