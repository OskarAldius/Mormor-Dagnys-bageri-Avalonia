using Core.Entities;

namespace Core.Specifications;

public class InventorySpecification : BaseSpecification<Inventory>
{
    public InventorySpecification(string? searchValue, int? id = null) : base(inventory =>
        (id == null || inventory.Id == id)
        && (string.IsNullOrWhiteSpace(searchValue)
            || inventory.Ingredient.IngredientName.ToLower().Contains(searchValue.ToLower())))
    {
        AddInclude("Ingredient.SupplierProducts.Supplier");
    }
}