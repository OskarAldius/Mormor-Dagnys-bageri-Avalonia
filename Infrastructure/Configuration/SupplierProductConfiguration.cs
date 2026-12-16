using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class SupplierProductConfiguration : IEntityTypeConfiguration<SupplierProduct>
{
    public void Configure(EntityTypeBuilder<SupplierProduct> builder)
    {
        builder.ToTable("supplierproducts");

        builder.Property(sp => sp.Id).HasColumnName("article_id");

        builder.Property(sp => sp.SupplierId).HasColumnName("supplier_id");

        builder.Property(sp => sp.IngredientId).HasColumnName("ingredient_id");

        builder.Property(sp => sp.ArticleNumber).HasColumnName("articlenum").HasMaxLength(40).IsRequired();

        builder.Property(sp => sp.PricePerKg).HasColumnName("priceperkg").HasPrecision(10, 2);


        builder.HasOne(sp => sp.Supplier).WithMany()
            .HasForeignKey(sp => sp.SupplierId).OnDelete(DeleteBehavior.SetNull);



        builder.HasOne(sp => sp.Ingredient)
            .WithMany(i => i.SupplierProducts)
            .HasForeignKey(sp => sp.IngredientId)
            .OnDelete(DeleteBehavior.Restrict);

    }
}