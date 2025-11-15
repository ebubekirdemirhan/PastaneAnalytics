namespace PastaneAnalytics.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty; // Cheesecake, Brownie, Pasta, vb.
    public decimal UnitPrice { get; set; }
    public List<ProductIngredient> Ingredients { get; set; } = new();
    public List<Sale> Sales { get; set; } = new();
}

public class ProductIngredient
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int IngredientId { get; set; }
    public decimal Quantity { get; set; } // Ürün başına kullanılan miktar
    public string Unit { get; set; } = string.Empty; // kg, gr, lt, vb.
    
    public Product Product { get; set; } = null!;
    public Ingredient Ingredient { get; set; } = null!;
}

