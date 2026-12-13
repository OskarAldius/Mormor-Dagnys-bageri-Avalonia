using Core.Entities;

namespace Core.Specifications;

public class RecipeSpecification : BaseSpecification<Recipe>
{
    public RecipeSpecification(string? searchValue, string? sort) : base(c => string.IsNullOrWhiteSpace(searchValue)
     || c.Product.ProductName.ToLower().Contains(searchValue.ToLower())
     )
    {
        AddInclude(r => r.Product);
        AddInclude("RecipeIngredients.Ingredient");
    }
}
