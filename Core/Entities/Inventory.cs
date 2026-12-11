namespace Core.Entities;

public class Inventory : BaseEntity
{
    public int IngredientId { get; set; }
    public decimal QuantityKg { get; set; }
    public decimal MinimumStockLevelKg { get; set; }
    public Ingredient Ingredient { get; set; } = null!;
}