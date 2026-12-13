using System.Linq;
using Client.DTOs;
using Core.Entities;

namespace Client.Extensions;

public static class RecipeMapping
{
    public static RecipeListDto MapTo(this Recipe recipe) => new()
    {
        Id = recipe.Id,
        ProductName = recipe.Product.ProductName,
        IngredientCount = recipe.RecipeIngredients.Count,
        Ingredients = recipe.RecipeIngredients
        .Select(r => new RecipeIngredientListDto
        {
            IngredientName = r.Ingredient.IngredientName,
            AmountKg = r.AmountKg
        })
        .ToList()
    };
}
