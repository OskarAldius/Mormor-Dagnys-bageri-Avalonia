using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class InventoryConfiguration : IEntityTypeConfiguration<Inventory>
{
    public void Configure(EntityTypeBuilder<Inventory> builder)
    {
        builder.ToTable("inventory");
        builder.Property(i => i.Id)
                .HasColumnName("id");

        builder.Property(i => i.IngredientId)
                .HasColumnName("ingredient_id");

        builder.Property(i => i.QuantityKg)
                .HasColumnName("quantity_kg")
                .HasPrecision(10, 3);

        builder.Property(i => i.MinimumStockLevelKg)
        .HasColumnName("minimumstocklevel_kg")
        .HasPrecision(10, 3);

        builder.HasOne(i => i.Ingredient).WithOne()
            .HasForeignKey<Inventory>(i => i.IngredientId).OnDelete(DeleteBehavior.Restrict);
    }
}
