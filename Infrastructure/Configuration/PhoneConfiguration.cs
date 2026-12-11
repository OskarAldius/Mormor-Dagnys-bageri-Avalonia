using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class PhoneConfiguration : IEntityTypeConfiguration<Phone>
{
    public void Configure(EntityTypeBuilder<Phone> builder)
    {
        builder.ToTable("phones");
        builder.Property(p => p.Id)
            .HasColumnName("id");

        builder.Property(p => p.Number).HasColumnName("phone").HasMaxLength(60).IsRequired();
    }
}
