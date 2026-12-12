namespace Client.DTOs;

public class InventoryListDto
{
    public int Id { get; set; }
    public decimal QuantityKg { get; set; }
    public decimal MinimumStockLevelKg { get; set; }
    public required string IngredientName { get; set; }



}
