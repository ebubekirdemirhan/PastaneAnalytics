namespace PastaneAnalytics.Services;

public interface IAnalyticsService
{
    Task<Dictionary<DayOfWeek, int>> GetSalesByDayOfWeekAsync(int? productId = null);
    Task<Dictionary<int, int>> GetSalesByMonthAsync(int? productId = null);
    Task<Dictionary<string, int>> GetSalesBySeasonAsync(int? productId = null);
    Task<Dictionary<int, int>> GetSalesByHourAsync(int? productId = null);
    Task<double> GetAverageDailySalesAsync();
    Task<Dictionary<string, int>> GetTopProductsBySalesAsync(int top = 10);
    Task<Dictionary<string, decimal>> GetRevenueByPeriodAsync(DateTime startDate, DateTime endDate);
}

