using Microsoft.AspNetCore.Mvc;
using PastaneAnalytics.Services;

namespace PastaneAnalytics.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ForecastController : ControllerBase
{
    private readonly IForecastService _forecastService;

    public ForecastController(IForecastService forecastService)
    {
        _forecastService = forecastService;
    }

    [HttpGet("product/{productId}")]
    public async Task<IActionResult> ForecastProductSales(
        int productId,
        [FromQuery] DateTime startDate,
        [FromQuery] int horizon = 90)
    {
        try
        {
            var result = await _forecastService.ForecastProductSalesAsync(productId, startDate, horizon);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new { Error = ex.Message });
        }
    }

    [HttpGet("daily")]
    public async Task<IActionResult> ForecastDailySales(
        [FromQuery] DateTime startDate,
        [FromQuery] int horizon = 90)
    {
        try
        {
            var result = await _forecastService.ForecastDailySalesAsync(startDate, horizon);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new { Error = ex.Message });
        }
    }

    [HttpGet("all-products")]
    public async Task<IActionResult> ForecastAllProducts(
        [FromQuery] DateTime startDate,
        [FromQuery] int horizon = 90)
    {
        try
        {
            var result = await _forecastService.ForecastAllProductsAsync(startDate, horizon);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new { Error = ex.Message });
        }
    }

    [HttpGet("ingredients")]
    public async Task<IActionResult> ForecastIngredientNeeds(
        [FromQuery] DateTime startDate,
        [FromQuery] int horizon = 90)
    {
        try
        {
            var result = await _forecastService.ForecastIngredientNeedsAsync(startDate, horizon);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new { Error = ex.Message });
        }
    }
}

