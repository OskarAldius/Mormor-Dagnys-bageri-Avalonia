using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
{
    public void Configure(EntityTypeBuilder<Supplier> builder)
    {
        builder.ToTable("suppliers");
        builder.Property(s => s.Id).HasColumnName("id");

        builder.Property(s => s.Name).HasColumnName("name").HasMaxLength(80).IsRequired();

        builder.Property(s => s.ContactPerson).HasColumnName("contactperson").HasMaxLength(60).IsRequired();


        builder.Property(s => s.AddressId).HasColumnName("address_id");

        builder.Property(s => s.EmailId).HasColumnName("email_id");

        builder.Property(s => s.PhoneId).HasColumnName("phone_id");


        builder.HasOne(s => s.Address).WithMany()
            .HasForeignKey(s => s.AddressId).OnDelete(DeleteBehavior.Restrict);


        builder.HasOne(s => s.Email).WithMany()
            .HasForeignKey(s => s.EmailId).OnDelete(DeleteBehavior.Restrict);


        builder.HasOne(s => s.Phone).WithMany()
            .HasForeignKey(s => s.PhoneId).OnDelete(DeleteBehavior.Restrict);
    }
}