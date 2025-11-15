namespace PastaneAnalytics.Models;

public class Ingredient
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty; // kg, gr, lt, vb.
    public decimal CurrentStock { get; set; }
    public List<ProductIngredient> ProductIngredients { get; set; } = new();
}

