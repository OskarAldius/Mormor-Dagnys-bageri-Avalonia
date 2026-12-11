namespace Core.Entities;

public class Product : BaseEntity
{
    public required string ProductName { get; set; }
    public Recipe? Recipe { get; set; }
}
