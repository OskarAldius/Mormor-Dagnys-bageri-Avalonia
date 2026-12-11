using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class EmailConfiguration : IEntityTypeConfiguration<Email>
{
    public void Configure(EntityTypeBuilder<Email> builder)
    {
        builder.ToTable("emails");
        builder.Property(e => e.Id)
                .HasColumnName("id");
        builder.Property(e => e.EmailAddress)
                .HasColumnName("email")
                .HasMaxLength(60).IsRequired();
    }
}
