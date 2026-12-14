using Core.Entities;

namespace Core.Specifications;

public class PurchaseSpecification : BaseSpecification<Purchase>
{
    public PurchaseSpecification(string? searchValue, string? sort) : base(p =>
        string.IsNullOrWhiteSpace(searchValue)
        || p.Article.Supplier!.Name.ToLower().Contains(searchValue.ToLower())
        || p.Article.Ingredient.IngredientName.ToLower().Contains(searchValue.ToLower()))
    {
        AddInclude("Article.Supplier");
        AddInclude("Article.Ingredient");

    }
}