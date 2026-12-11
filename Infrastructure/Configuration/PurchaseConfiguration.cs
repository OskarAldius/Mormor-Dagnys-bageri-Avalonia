using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class PurchaseConfiguration : IEntityTypeConfiguration<Purchase>
{
    public void Configure(EntityTypeBuilder<Purchase> builder)
    {
        builder.ToTable("purchase");
        builder.Property(p => p.Id).HasColumnName("purchase_id");

        builder.Property(p => p.ArticleId).HasColumnName("article_id");

        builder.Property(p => p.DateOfPurchase).HasColumnName("dateofpurchase");

        builder.Property(p => p.AmountKg).HasColumnName("amount_kg").HasPrecision(10, 3);

        builder.HasOne(p => p.Article).WithMany()
            .HasForeignKey(p => p.ArticleId).OnDelete(DeleteBehavior.Restrict);
    }
}