namespace Client.DTOs;

public class PurchaseListDto
{
    public int Id { get; set; }
    public required string DateOfPurchase { get; set; } = string.Empty;
    public required string SupplierName { get; set; } = string.Empty;
    public required string IngredientName { get; set; } = string.Empty;
    public required string ArticleNumber { get; set; } = string.Empty;
    public decimal AmountKg { get; set; }
    public decimal PricePerKg { get; set; }
    public decimal TotalPrice { get; set; }
}
