using Microsoft.EntityFrameworkCore;
using PastaneAnalytics.Data;
using PastaneAnalytics.Models;

namespace PastaneAnalytics.Services;

public class DataSeedService
{
    private readonly PastaneDbContext _context;
    private readonly Random _random = new();

    public DataSeedService(PastaneDbContext context)
    {
        _context = context;
    }

    public async Task SeedDataAsync()
    {
        if (await _context.Products.AnyAsync())
        {
            return; // Veri zaten var
        }

        // Malzemeler
        var ingredients = new List<Ingredient>
        {
            new() { Name = "Çikolata", Unit = "kg", CurrentStock = 50 },
            new() { Name = "Tereyağı", Unit = "kg", CurrentStock = 30 },
            new() { Name = "Krema", Unit = "lt", CurrentStock = 40 },
            new() { Name = "Vişne", Unit = "kg", CurrentStock = 20 },
            new() { Name = "Un", Unit = "kg", CurrentStock = 100 },
            new() { Name = "Şeker", Unit = "kg", CurrentStock = 80 },
            new() { Name = "Yumurta", Unit = "adet", CurrentStock = 500 },
            new() { Name = "Peynir", Unit = "kg", CurrentStock = 25 }
        };

        await _context.Ingredients.AddRangeAsync(ingredients);
        await _context.SaveChangesAsync();

        // Ürünler
        var products = new List<Product>
        {
            new() { Name = "Vişneli Cheesecake", Category = "Cheesecake", UnitPrice = 85.00m },
            new() { Name = "Çikolatalı Cheesecake", Category = "Cheesecake", UnitPrice = 90.00m },
            new() { Name = "Brownie", Category = "Brownie", UnitPrice = 45.00m },
            new() { Name = "Çikolatalı Pasta", Category = "Pasta", UnitPrice = 120.00m },
            new() { Name = "Meyveli Pasta", Category = "Pasta", UnitPrice = 110.00m },
            new() { Name = "Sade Cheesecake", Category = "Cheesecake", UnitPrice = 80.00m }
        };

        await _context.Products.AddRangeAsync(products);
        await _context.SaveChangesAsync();

        // Ürün-Malzeme ilişkileri
        var productIngredients = new List<ProductIngredient>
        {
            // Vişneli Cheesecake
            new() { ProductId = 1, IngredientId = 8, Quantity = 0.3m, Unit = "kg" }, // Peynir
            new() { ProductId = 1, IngredientId = 4, Quantity = 0.2m, Unit = "kg" }, // Vişne
            new() { ProductId = 1, IngredientId = 5, Quantity = 0.1m, Unit = "kg" }, // Un
            new() { ProductId = 1, IngredientId = 6, Quantity = 0.1m, Unit = "kg" }, // Şeker
            
            // Çikolatalı Cheesecake
            new() { ProductId = 2, IngredientId = 8, Quantity = 0.3m, Unit = "kg" },
            new() { ProductId = 2, IngredientId = 1, Quantity = 0.2m, Unit = "kg" }, // Çikolata
            new() { ProductId = 2, IngredientId = 5, Quantity = 0.1m, Unit = "kg" },
            new() { ProductId = 2, IngredientId = 6, Quantity = 0.1m, Unit = "kg" },
            
            // Brownie
            new() { ProductId = 3, IngredientId = 1, Quantity = 0.3m, Unit = "kg" },
            new() { ProductId = 3, IngredientId = 2, Quantity = 0.2m, Unit = "kg" }, // Tereyağı
            new() { ProductId = 3, IngredientId = 5, Quantity = 0.15m, Unit = "kg" },
            new() { ProductId = 3, IngredientId = 6, Quantity = 0.2m, Unit = "kg" },
            
            // Çikolatalı Pasta
            new() { ProductId = 4, IngredientId = 1, Quantity = 0.4m, Unit = "kg" },
            new() { ProductId = 4, IngredientId = 3, Quantity = 0.3m, Unit = "lt" }, // Krema
            new() { ProductId = 4, IngredientId = 5, Quantity = 0.2m, Unit = "kg" },
            new() { ProductId = 4, IngredientId = 6, Quantity = 0.15m, Unit = "kg" },
            
            // Meyveli Pasta
            new() { ProductId = 5, IngredientId = 3, Quantity = 0.3m, Unit = "lt" },
            new() { ProductId = 5, IngredientId = 5, Quantity = 0.2m, Unit = "kg" },
            new() { ProductId = 5, IngredientId = 6, Quantity = 0.15m, Unit = "kg" },
            
            // Sade Cheesecake
            new() { ProductId = 6, IngredientId = 8, Quantity = 0.3m, Unit = "kg" },
            new() { ProductId = 6, IngredientId = 5, Quantity = 0.1m, Unit = "kg" },
            new() { ProductId = 6, IngredientId = 6, Quantity = 0.1m, Unit = "kg" }
        };

        await _context.ProductIngredients.AddRangeAsync(productIngredients);
        await _context.SaveChangesAsync();

        // Müşteriler
        var customers = new List<Customer>();
        for (int i = 1; i <= 50; i++)
        {
            customers.Add(new Customer
            {
                Name = $"Müşteri {i}",
                Email = $"musteri{i}@email.com",
                Phone = $"555-{i:D4}",
                FirstPurchaseDate = DateTime.Now.AddDays(-_random.Next(365)),
                LastPurchaseDate = DateTime.Now.AddDays(-_random.Next(30)),
                TotalPurchases = 0,
                TotalSpent = 0,
                CustomerSegment = "Bronze",
                LoyaltyScore = 0
            });
        }

        await _context.Customers.AddRangeAsync(customers);
        await _context.SaveChangesAsync();

        // Satışlar (2025 yılı için)
        var sales = new List<Sale>();
        var startDate = new DateTime(2025, 1, 1);
        var endDate = new DateTime(2025, 12, 31);

        for (var date = startDate; date <= endDate; date = date.AddDays(1))
        {
            // Hafta sonu daha fazla satış
            var isWeekend = date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday;
            var dailySalesCount = isWeekend ? _random.Next(15, 35) : _random.Next(8, 20);

            for (int i = 0; i < dailySalesCount; i++)
            {
                var product = products[_random.Next(products.Count)];
                var customer = customers[_random.Next(customers.Count)];
                var quantity = _random.Next(1, 4);
                var hour = _random.Next(8, 20); // 08:00 - 20:00 arası
                
                // Brownie hafta sonu daha çok satılıyor
                if (isWeekend && product.Name == "Brownie")
                {
                    quantity = _random.Next(2, 5);
                }

                var sale = new Sale
                {
                    ProductId = product.Id,
                    CustomerId = customer.Id,
                    Quantity = quantity,
                    UnitPrice = product.UnitPrice,
                    TotalAmount = product.UnitPrice * quantity,
                    SaleDate = date.AddHours(hour),
                    Hour = hour,
                    DayOfWeek = date.DayOfWeek,
                    Month = date.Month,
                    Year = date.Year,
                    Season = GetSeason(date.Month)
                };

                sales.Add(sale);

                // Müşteri istatistiklerini güncelle
                customer.TotalPurchases++;
                customer.TotalSpent += sale.TotalAmount;
                if (customer.FirstPurchaseDate > date)
                    customer.FirstPurchaseDate = date;
                if (customer.LastPurchaseDate < date)
                    customer.LastPurchaseDate = date;
            }
        }

        await _context.Sales.AddRangeAsync(sales);
        await _context.SaveChangesAsync();
    }

    private string GetSeason(int month)
    {
        return month switch
        {
            >= 3 and <= 5 => "İlkbahar",
            >= 6 and <= 8 => "Yaz",
            >= 9 and <= 11 => "Sonbahar",
            _ => "Kış"
        };
    }
}

