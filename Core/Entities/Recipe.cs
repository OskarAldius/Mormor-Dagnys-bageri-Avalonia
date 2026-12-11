namespace Core.Entities;

public class Recipe : BaseEntity
{
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public List<RecipeIngredient> RecipeIngredients { get; set; } = [];
}

