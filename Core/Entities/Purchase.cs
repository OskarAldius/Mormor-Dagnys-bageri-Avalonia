namespace Core.Entities;

public class Purchase : BaseEntity
{
    public int ArticleId { get; set; }
    public DateOnly DateOfPurchase { get; set; }
    public decimal AmountKg { get; set; }
    public SupplierProduct Article { get; set; } = null!;
}
