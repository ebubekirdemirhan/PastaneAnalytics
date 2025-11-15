using Microsoft.AspNetCore.Mvc;
using PastaneAnalytics.Services;

namespace PastaneAnalytics.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AnalyticsController : ControllerBase
{
    private readonly IAnalyticsService _analyticsService;

    public AnalyticsController(IAnalyticsService analyticsService)
    {
        _analyticsService = analyticsService;
    }

    [HttpGet("sales-by-day-of-week")]
    public async Task<IActionResult> GetSalesByDayOfWeek([FromQuery] int? productId = null)
    {
        var result = await _analyticsService.GetSalesByDayOfWeekAsync(productId);
        return Ok(result);
    }

    [HttpGet("sales-by-month")]
    public async Task<IActionResult> GetSalesByMonth([FromQuery] int? productId = null)
    {
        var result = await _analyticsService.GetSalesByMonthAsync(productId);
        return Ok(result);
    }

    [HttpGet("sales-by-season")]
    public async Task<IActionResult> GetSalesBySeason([FromQuery] int? productId = null)
    {
        var result = await _analyticsService.GetSalesBySeasonAsync(productId);
        return Ok(result);
    }

    [HttpGet("sales-by-hour")]
    public async Task<IActionResult> GetSalesByHour([FromQuery] int? productId = null)
    {
        var result = await _analyticsService.GetSalesByHourAsync(productId);
        return Ok(result);
    }

    [HttpGet("average-daily-sales")]
    public async Task<IActionResult> GetAverageDailySales()
    {
        var result = await _analyticsService.GetAverageDailySalesAsync();
        return Ok(new { AverageDailySales = result });
    }

    [HttpGet("top-products")]
    public async Task<IActionResult> GetTopProducts([FromQuery] int top = 10)
    {
        var result = await _analyticsService.GetTopProductsBySalesAsync(top);
        return Ok(result);
    }

    [HttpGet("revenue-by-period")]
    public async Task<IActionResult> GetRevenueByPeriod([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
    {
        var result = await _analyticsService.GetRevenueByPeriodAsync(startDate, endDate);
        return Ok(result);
    }
}

