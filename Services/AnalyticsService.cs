using Microsoft.EntityFrameworkCore;
using PastaneAnalytics.Data;

namespace PastaneAnalytics.Services;

public class AnalyticsService : IAnalyticsService
{
    private readonly PastaneDbContext _context;

    public AnalyticsService(PastaneDbContext context)
    {
        _context = context;
    }

    public async Task<Dictionary<DayOfWeek, int>> GetSalesByDayOfWeekAsync(int? productId = null)
    {
        var query = _context.Sales.AsQueryable();
        
        if (productId.HasValue)
        {
            query = query.Where(s => s.ProductId == productId.Value);
        }

        var result = await query
            .GroupBy(s => s.DayOfWeek)
            .Select(g => new { Day = g.Key, Total = g.Sum(s => s.Quantity) })
            .ToListAsync();

        return result.ToDictionary(r => r.Day, r => r.Total);
    }

    public async Task<Dictionary<int, int>> GetSalesByMonthAsync(int? productId = null)
    {
        var query = _context.Sales.AsQueryable();
        
        if (productId.HasValue)
        {
            query = query.Where(s => s.ProductId == productId.Value);
        }

        var result = await query
            .GroupBy(s => s.Month)
            .Select(g => new { Month = g.Key, Total = g.Sum(s => s.Quantity) })
            .ToListAsync();

        return result.ToDictionary(r => r.Month, r => r.Total);
    }

    public async Task<Dictionary<string, int>> GetSalesBySeasonAsync(int? productId = null)
    {
        var query = _context.Sales.AsQueryable();
        
        if (productId.HasValue)
        {
            query = query.Where(s => s.ProductId == productId.Value);
        }

        var result = await query
            .GroupBy(s => s.Season)
            .Select(g => new { Season = g.Key, Total = g.Sum(s => s.Quantity) })
            .ToListAsync();

        return result.ToDictionary(r => r.Season, r => r.Total);
    }

    public async Task<Dictionary<int, int>> GetSalesByHourAsync(int? productId = null)
    {
        var query = _context.Sales.AsQueryable();
        
        if (productId.HasValue)
        {
            query = query.Where(s => s.ProductId == productId.Value);
        }

        var result = await query
            .GroupBy(s => s.Hour)
            .Select(g => new { Hour = g.Key, Total = g.Sum(s => s.Quantity) })
            .OrderBy(r => r.Hour)
            .ToListAsync();

        return result.ToDictionary(r => r.Hour, r => r.Total);
    }

    public async Task<double> GetAverageDailySalesAsync()
    {
        var totalSales = await _context.Sales.SumAsync(s => s.Quantity);
        var uniqueDays = await _context.Sales
            .Select(s => s.SaleDate.Date)
            .Distinct()
            .CountAsync();

        return uniqueDays > 0 ? (double)totalSales / uniqueDays : 0;
    }

    public async Task<Dictionary<string, int>> GetTopProductsBySalesAsync(int top = 10)
    {
        var result = await _context.Sales
            .Include(s => s.Product)
            .GroupBy(s => s.Product.Name)
            .Select(g => new { ProductName = g.Key, Total = g.Sum(s => s.Quantity) })
            .OrderByDescending(r => r.Total)
            .Take(top)
            .ToListAsync();

        return result.ToDictionary(r => r.ProductName, r => r.Total);
    }

    public async Task<Dictionary<string, decimal>> GetRevenueByPeriodAsync(DateTime startDate, DateTime endDate)
    {
        var result = await _context.Sales
            .Where(s => s.SaleDate >= startDate && s.SaleDate <= endDate)
            .GroupBy(s => s.SaleDate.Date)
            .Select(g => new { Date = g.Key, Revenue = g.Sum(s => s.TotalAmount) })
            .ToListAsync();

        return result.ToDictionary(r => r.Date.ToString("yyyy-MM-dd"), r => r.Revenue);
    }
}

