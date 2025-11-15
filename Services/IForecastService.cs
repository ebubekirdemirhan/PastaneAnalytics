using PastaneAnalytics.Models;

namespace PastaneAnalytics.Services;

public interface IForecastService
{
    Task<ForecastResult> ForecastProductSalesAsync(int productId, DateTime startDate, int horizon);
    Task<ForecastResult> ForecastDailySalesAsync(DateTime startDate, int horizon);
    Task<Dictionary<int, ForecastResult>> ForecastAllProductsAsync(DateTime startDate, int horizon);
    Task<IngredientForecastResult> ForecastIngredientNeedsAsync(DateTime startDate, int horizon);
}

public class ForecastResult
{
    public List<ForecastPoint> Forecasts { get; set; } = new();
    public double ConfidenceLower { get; set; }
    public double ConfidenceUpper { get; set; }
    public double AverageForecast { get; set; }
}

public class ForecastPoint
{
    public DateTime Date { get; set; }
    public double ForecastedValue { get; set; }
    public double LowerBound { get; set; }
    public double UpperBound { get; set; }
}

public class IngredientForecastResult
{
    public Dictionary<string, List<IngredientForecastPoint>> IngredientForecasts { get; set; } = new();
    public Dictionary<string, decimal> TotalNeeded { get; set; } = new();
}

public class IngredientForecastPoint
{
    public DateTime Date { get; set; }
    public string IngredientName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;
}

