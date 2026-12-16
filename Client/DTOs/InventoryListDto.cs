namespace Client.DTOs;

public class InventoryListDto
{
    public int Id { get; set; }
    public decimal QuantityKg { get; set; }
    public decimal MinimumStockLevelKg { get; set; }
    public required string IngredientName { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public string? ArticleNumber { get; set; }
    public decimal? PricePerKg { get; set; }




}
