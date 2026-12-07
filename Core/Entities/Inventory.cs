namespace Core.Entities;

public class Inventory
{
    public int IngredientId { get; set; }
    public float QuantityKg { get; set; }
    public float MinimumStockLevelKg { get; set; }
}
