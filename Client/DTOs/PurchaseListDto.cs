namespace Client.DTOs;

public class PurchaseListDto
{
    public int Id { get; set; }
    public required string DateOfPurchase { get; set; }
    public required string SupplierName { get; set; }
    public required string IngredientName { get; set; }
    public required string ArticleNumber { get; set; }
    public decimal AmountKg { get; set; }
    public decimal PricePerKg { get; set; }
    public decimal TotalPrice { get; set; }
}
