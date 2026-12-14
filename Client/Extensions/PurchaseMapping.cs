using Client.DTOs;
using Core.Entities;

namespace Client.Extensions;

public static class PurchaseMapping
{
    public static PurchaseListDto MapTo(this Purchase purchase) => new()
    {
        Id = purchase.Id,
        DateOfPurchase = purchase.DateOfPurchase.ToString("yyyy-MM-dd"),
        SupplierName = purchase.Article.Supplier?.Name ?? "Saknar leverantör",
        IngredientName = purchase.Article.Ingredient.IngredientName,
        ArticleNumber = purchase.Article.ArticleNumber,
        AmountKg = purchase.AmountKg,
        PricePerKg = purchase.Article.PricePerKg,
        TotalPrice = purchase.AmountKg * purchase.Article.PricePerKg
    };
}
