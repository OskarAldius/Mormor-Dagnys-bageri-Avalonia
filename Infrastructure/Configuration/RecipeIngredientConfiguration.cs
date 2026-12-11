using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class RecipeIngredientConfiguration : IEntityTypeConfiguration<RecipeIngredient>
{
    public void Configure(EntityTypeBuilder<RecipeIngredient> builder)
    {
        builder.ToTable("recipeingredients");

        builder.HasKey(ri => new { ri.RecipeId, ri.IngredientId });

        builder.Property(ri => ri.RecipeId).HasColumnName("recipe_id");

        builder.Property(ri => ri.IngredientId).HasColumnName("ingredient_id");

        builder.Property(ri => ri.AmountKg).HasColumnName("amount_kg").HasPrecision(10, 3);



        builder.HasOne(ri => ri.Recipe).WithMany(r => r.RecipeIngredients)
            .HasForeignKey(ri => ri.RecipeId).OnDelete(DeleteBehavior.Restrict);



        builder.HasOne(ri => ri.Ingredient).WithMany()
            .HasForeignKey(ri => ri.IngredientId).OnDelete(DeleteBehavior.Restrict);
    }
}
