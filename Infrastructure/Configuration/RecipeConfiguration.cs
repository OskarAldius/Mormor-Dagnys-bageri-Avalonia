using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class RecipeConfiguration : IEntityTypeConfiguration<Recipe>
{
    public void Configure(EntityTypeBuilder<Recipe> builder)
    {
        builder.ToTable("recipes");

        builder.Property(r => r.Id).HasColumnName("id");

        builder.Property(r => r.ProductId).HasColumnName("product_id");


        builder.HasOne(r => r.Product).WithOne(p => p.Recipe)
            .HasForeignKey<Recipe>(r => r.ProductId).OnDelete(DeleteBehavior.Restrict);
    }
}
