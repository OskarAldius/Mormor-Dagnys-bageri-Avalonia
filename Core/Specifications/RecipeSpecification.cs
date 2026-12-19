using Core.Entities;

namespace Core.Specifications;

public class RecipeSpecification : BaseSpecification<Recipe>
{
    public RecipeSpecification(string? searchValue) : base(recipe =>
        string.IsNullOrWhiteSpace(searchValue)
        || recipe.Product.ProductName.ToLower().Contains(searchValue.ToLower()))
    {
        AddInclude(recipe => recipe.Product);
        AddInclude("RecipeIngredients.Ingredient");
    }
}