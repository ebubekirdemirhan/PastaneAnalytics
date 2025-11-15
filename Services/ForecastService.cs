using Microsoft.EntityFrameworkCore;
using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Transforms.TimeSeries;
using PastaneAnalytics.Data;
using PastaneAnalytics.Models;

namespace PastaneAnalytics.Services;

public class ForecastService : IForecastService
{
    private readonly PastaneDbContext _context;
    private readonly MLContext _mlContext;

    public ForecastService(PastaneDbContext context)
    {
        _context = context;
        _mlContext = new MLContext(seed: 0);
    }

    public async Task<ForecastResult> ForecastProductSalesAsync(int productId, DateTime startDate, int horizon)
    {
        var historicalData = await _context.Sales
            .Where(s => s.ProductId == productId && s.SaleDate < startDate)
            .GroupBy(s => s.SaleDate.Date)
            .Select(g => new { Date = g.Key, Quantity = g.Sum(s => s.Quantity) })
            .OrderBy(x => x.Date)
            .ToListAsync();

        if (historicalData.Count < 30)
        {
            throw new InvalidOperationException("Yeterli geçmiş veri yok. En az 30 günlük veri gereklidir.");
        }

        return ForecastTimeSeries(historicalData.Select(d => (double)d.Quantity).ToList(), startDate, horizon);
    }

    public async Task<ForecastResult> ForecastDailySalesAsync(DateTime startDate, int horizon)
    {
        var historicalData = await _context.Sales
            .Where(s => s.SaleDate < startDate)
            .GroupBy(s => s.SaleDate.Date)
            .Select(g => new { Date = g.Key, TotalQuantity = g.Sum(s => s.Quantity) })
            .OrderBy(x => x.Date)
            .ToListAsync();

        if (historicalData.Count < 30)
        {
            throw new InvalidOperationException("Yeterli geçmiş veri yok.");
        }

        return ForecastTimeSeries(historicalData.Select(d => (double)d.TotalQuantity).ToList(), startDate, horizon);
    }

    public async Task<Dictionary<int, ForecastResult>> ForecastAllProductsAsync(DateTime startDate, int horizon)
    {
        var productIds = await _context.Products.Select(p => p.Id).ToListAsync();
        var results = new Dictionary<int, ForecastResult>();

        foreach (var productId in productIds)
        {
            try
            {
                var forecast = await ForecastProductSalesAsync(productId, startDate, horizon);
                results[productId] = forecast;
            }
            catch
            {
                // Yeterli veri yoksa atla
            }
        }

        return results;
    }

    public async Task<IngredientForecastResult> ForecastIngredientNeedsAsync(DateTime startDate, int horizon)
    {
        var products = await _context.Products
            .Include(p => p.Ingredients)
            .ThenInclude(pi => pi.Ingredient)
            .ToListAsync();

        var productForecasts = await ForecastAllProductsAsync(startDate, horizon);
        var ingredientForecasts = new Dictionary<string, List<IngredientForecastPoint>>();
        var totalNeeded = new Dictionary<string, decimal>();

        foreach (var productForecast in productForecasts)
        {
            var product = products.FirstOrDefault(p => p.Id == productForecast.Key);
            if (product == null) continue;

            foreach (var forecastPoint in productForecast.Value.Forecasts)
            {
                foreach (var ingredient in product.Ingredients)
                {
                    var ingredientName = ingredient.Ingredient.Name;
                    var neededQuantity = (decimal)forecastPoint.ForecastedValue * ingredient.Quantity;

                    if (!ingredientForecasts.ContainsKey(ingredientName))
                    {
                        ingredientForecasts[ingredientName] = new List<IngredientForecastPoint>();
                        totalNeeded[ingredientName] = 0;
                    }

                    ingredientForecasts[ingredientName].Add(new IngredientForecastPoint
                    {
                        Date = forecastPoint.Date,
                        IngredientName = ingredientName,
                        Quantity = neededQuantity,
                        Unit = ingredient.Unit
                    });

                    totalNeeded[ingredientName] += neededQuantity;
                }
            }
        }

        return new IngredientForecastResult
        {
            IngredientForecasts = ingredientForecasts,
            TotalNeeded = totalNeeded
        };
    }

    private ForecastResult ForecastTimeSeries(List<double> data, DateTime startDate, int horizon)
    {
        // ML.NET Time Series Forecasting using SSA
        var timeSeriesData = data.Select((value, index) => new TimeSeriesData 
        { 
            Value = (float)value, 
            Time = index 
        }).ToList();

        var dataView = _mlContext.Data.LoadFromEnumerable(timeSeriesData);

        var windowSize = Math.Max(7, Math.Min(30, data.Count / 3));
        var seriesLength = Math.Max(windowSize * 2, Math.Min(60, data.Count));

        var pipeline = _mlContext.Forecasting.ForecastBySsa(
            outputColumnName: nameof(TimeSeriesForecast.Forecast),
            inputColumnName: nameof(TimeSeriesData.Value),
            windowSize: windowSize,
            seriesLength: seriesLength,
            trainSize: data.Count,
            horizon: horizon,
            confidenceLevel: 0.95f,
            confidenceLowerBoundColumn: nameof(TimeSeriesForecast.LowerBound),
            confidenceUpperBoundColumn: nameof(TimeSeriesForecast.UpperBound)
        );

        var model = pipeline.Fit(dataView);
        var forecastEngine = model.CreateTimeSeriesEngine<TimeSeriesData, TimeSeriesForecast>(_mlContext);
        var forecast = forecastEngine.Predict();

        var forecasts = new List<ForecastPoint>();
        for (int i = 0; i < horizon && i < forecast.Forecast.Length; i++)
        {
            forecasts.Add(new ForecastPoint
            {
                Date = startDate.AddDays(i),
                ForecastedValue = forecast.Forecast[i],
                LowerBound = forecast.LowerBound[i],
                UpperBound = forecast.UpperBound[i]
            });
        }

        return new ForecastResult
        {
            Forecasts = forecasts,
            AverageForecast = forecast.Forecast.Length > 0 ? forecast.Forecast.Average() : 0,
            ConfidenceLower = forecast.LowerBound.Length > 0 ? forecast.LowerBound.Min() : 0,
            ConfidenceUpper = forecast.UpperBound.Length > 0 ? forecast.UpperBound.Max() : 0
        };
    }

    private class TimeSeriesData
    {
        public float Value { get; set; }
        public int Time { get; set; }
    }

    private class TimeSeriesForecast
    {
        [VectorType]
        public float[] Forecast { get; set; } = Array.Empty<float>();

        [VectorType]
        public float[] LowerBound { get; set; } = Array.Empty<float>();

        [VectorType]
        public float[] UpperBound { get; set; } = Array.Empty<float>();
    }
}

