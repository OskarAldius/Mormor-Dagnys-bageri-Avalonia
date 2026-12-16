namespace Core.Entities;

public class Ingredient : BaseEntity
{
    public required string IngredientName { get; set; }
    public ICollection<SupplierProduct> SupplierProducts { get; set; } = [];
}
