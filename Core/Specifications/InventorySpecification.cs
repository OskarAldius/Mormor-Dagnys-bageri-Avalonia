using Core.Entities;

namespace Core.Specifications;

public class InventorySpecification : BaseSpecification<Inventory>
{
    public InventorySpecification(string? searchValue, string? sort) : base(c => string.IsNullOrWhiteSpace(searchValue)
     || c.Ingredient.IngredientName.ToLower().Contains(searchValue.ToLower())
     )
    {
        AddInclude("Ingredient.SupplierProducts.Supplier");
    }
}
