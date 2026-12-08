namespace Core.Entities;

public class Purchase : BaseEntity
{
    public int ArticleId { get; set; }
    public DateOnly DateOfPurchase { get; set; }
    public float AmountKg { get; set; }
}
