using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class IngredientConfiguration : IEntityTypeConfiguration<Ingredient>
{
    public void Configure(EntityTypeBuilder<Ingredient> builder)
    {
        builder.ToTable("ingredients");

        builder.Property(i => i.Id)
                .HasColumnName("id");

        builder.Property(i => i.IngredientName)
        .HasColumnName("ingredient_name")
        .HasMaxLength(60).IsRequired();
    }
}
