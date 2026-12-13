using System.Collections.Generic;
using System.Linq;

namespace Client.DTOs;

public class RecipeListDto
{
    public int Id { get; set; }
    public required string ProductName { get; set; }
    public int IngredientCount { get; set; }
    public List<RecipeIngredientListDto> Ingredients { get; set; } = [];
    public string IngredientSummary => string.Join(", ", Ingredients.Select(i => $"{i.IngredientName} {i.AmountKg} kg"));
}
