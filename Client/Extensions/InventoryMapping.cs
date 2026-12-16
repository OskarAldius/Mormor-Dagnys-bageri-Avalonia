
using System.Linq;
using Client.DTOs;
using Core.Entities;

namespace Client.Extensions;

public static class InventoryMapping
{
    public static InventoryListDto MapTo(this Inventory inventory)
    {
        var supplierProduct = inventory.Ingredient.SupplierProducts
            .FirstOrDefault();

        return new InventoryListDto
        {
            Id = inventory.Id,
            QuantityKg = inventory.QuantityKg,
            MinimumStockLevelKg = inventory.MinimumStockLevelKg,
            IngredientName = inventory.Ingredient.IngredientName,

            SupplierName = supplierProduct?.Supplier?.Name ?? "null",

            ArticleNumber = supplierProduct?.ArticleNumber,
            PricePerKg = supplierProduct?.PricePerKg
        };
    }
}
