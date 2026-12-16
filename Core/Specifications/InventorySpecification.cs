using Core.Entities;

namespace Core.Specifications;

public class InventorySpecification : BaseSpecification<Inventory>
{
    public InventorySpecification(string? searchValue, string? sort, int? id = null) : base(c =>
        (id == null || c.Id == id)
        && (string.IsNullOrWhiteSpace(searchValue)
     || c.Ingredient.IngredientName.ToLower().Contains(searchValue.ToLower())))
    {
        AddInclude("Ingredient.SupplierProducts.Supplier");
    }
}
