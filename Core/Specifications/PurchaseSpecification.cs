using Core.Entities;

namespace Core.Specifications;

public class PurchaseSpecification : BaseSpecification<Purchase>
{
    public PurchaseSpecification(string? searchValue) : base(purchase =>
        string.IsNullOrWhiteSpace(searchValue)
        || purchase.Article.Supplier!.Name.ToLower().Contains(searchValue.ToLower())
        || purchase.Article.Ingredient.IngredientName.ToLower().Contains(searchValue.ToLower()))
    {
        AddInclude("Article.Supplier");
        AddInclude("Article.Ingredient");
    }
}