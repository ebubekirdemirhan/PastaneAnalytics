using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PastaneAnalytics.Data;
using PastaneAnalytics.Services;

namespace PastaneAnalytics.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomerController : ControllerBase
{
    private readonly ICustomerSegmentationService _segmentationService;
    private readonly PastaneDbContext _context;

    public CustomerController(
        ICustomerSegmentationService segmentationService,
        PastaneDbContext context)
    {
        _segmentationService = segmentationService;
        _context = context;
    }

    [HttpPost("calculate-loyalty")]
    public async Task<IActionResult> CalculateLoyaltyScores()
    {
        await _segmentationService.CalculateLoyaltyScoresAsync();
        return Ok(new { Message = "Sadakat skorları hesaplandı" });
    }

    [HttpPost("segment")]
    public async Task<IActionResult> SegmentCustomers()
    {
        await _segmentationService.SegmentCustomersAsync();
        return Ok(new { Message = "Müşteri segmentasyonu tamamlandı" });
    }

    [HttpGet("segment/{segment}")]
    public async Task<IActionResult> GetCustomersBySegment(string segment)
    {
        var customers = await _segmentationService.GetCustomersBySegmentAsync(segment);
        return Ok(customers);
    }

    [HttpGet("segment-distribution")]
    public async Task<IActionResult> GetSegmentDistribution()
    {
        var result = await _segmentationService.GetSegmentDistributionAsync();
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllCustomers()
    {
        var customers = await _context.Customers
            .OrderByDescending(c => c.LoyaltyScore)
            .ToListAsync();
        return Ok(customers);
    }
}

