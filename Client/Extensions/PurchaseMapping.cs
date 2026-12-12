using Client.DTOs;
using Core.Entities;

namespace Client.Extensions;

public static class PurchaseMapping
{
    public static PurchaseListDto MapTo(this Purchase p) => new()
    {
        Id = p.Id,
        DateOfPurchase = p.DateOfPurchase.ToString("yyyy-MM-dd"),
        SupplierName = p.Article.Supplier.Name,
        IngredientName = p.Article.Ingredient.IngredientName,
        ArticleNumber = p.Article.ArticleNumber,
        AmountKg = p.AmountKg,
        PricePerKg = p.Article.PricePerKg,
        TotalPrice = p.AmountKg * p.Article.PricePerKg
    };
}
