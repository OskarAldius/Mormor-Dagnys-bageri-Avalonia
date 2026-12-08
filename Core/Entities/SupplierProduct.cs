namespace Core.Entities;

public class SupplierProduct : BaseEntity
{
    public int SupplierId { get; set; }
    public int IngredientId { get; set; }
    public required string ArticleNumber { get; set; }
    public decimal PricePerKg { get; set; }
}
