using Microsoft.EntityFrameworkCore;
using PastaneAnalytics.Data;
using PastaneAnalytics.Models;

namespace PastaneAnalytics.Services;

public class CustomerSegmentationService : ICustomerSegmentationService
{
    private readonly PastaneDbContext _context;

    public CustomerSegmentationService(PastaneDbContext context)
    {
        _context = context;
    }

    public async Task CalculateLoyaltyScoresAsync()
    {
        var customers = await _context.Customers
            .Include(c => c.Sales)
            .ToListAsync();

        var allCustomers = customers.ToList();
        var maxPurchases = allCustomers.Any() ? allCustomers.Max(c => c.TotalPurchases) : 1;
        var maxSpent = allCustomers.Any() ? allCustomers.Max(c => c.TotalSpent) : 1;
        var maxDaysSinceFirstPurchase = allCustomers.Any() 
            ? allCustomers.Max(c => (DateTime.Now - c.FirstPurchaseDate).Days) : 1;

        foreach (var customer in customers)
        {
            var purchaseScore = maxPurchases > 0 
                ? (customer.TotalPurchases / (double)maxPurchases) * 40 
                : 0;
            
            var spendingScore = maxSpent > 0 
                ? (double)(customer.TotalSpent / maxSpent) * 30 
                : 0;
            
            var recencyScore = maxDaysSinceFirstPurchase > 0
                ? (1.0 - (DateTime.Now - customer.LastPurchaseDate).Days / (double)maxDaysSinceFirstPurchase) * 20
                : 0;
            
            var frequencyScore = customer.TotalPurchases > 0 && maxDaysSinceFirstPurchase > 0
                ? Math.Min((customer.TotalPurchases / (double)maxDaysSinceFirstPurchase) * 365 * 10, 10)
                : 0;

            customer.LoyaltyScore = (int)Math.Min(100, purchaseScore + spendingScore + recencyScore + frequencyScore);
        }

        await _context.SaveChangesAsync();
    }

    public async Task SegmentCustomersAsync()
    {
        await CalculateLoyaltyScoresAsync();

        var customers = await _context.Customers.ToListAsync();

        foreach (var customer in customers)
        {
            if (customer.LoyaltyScore >= 80)
            {
                customer.CustomerSegment = "Platinum";
            }
            else if (customer.LoyaltyScore >= 60)
            {
                customer.CustomerSegment = "Gold";
            }
            else if (customer.LoyaltyScore >= 40)
            {
                customer.CustomerSegment = "Silver";
            }
            else
            {
                customer.CustomerSegment = "Bronze";
            }
        }

        await _context.SaveChangesAsync();
    }

    public async Task<List<Customer>> GetCustomersBySegmentAsync(string segment)
    {
        return await _context.Customers
            .Where(c => c.CustomerSegment == segment)
            .OrderByDescending(c => c.LoyaltyScore)
            .ToListAsync();
    }

    public async Task<Dictionary<string, int>> GetSegmentDistributionAsync()
    {
        var result = await _context.Customers
            .GroupBy(c => c.CustomerSegment)
            .Select(g => new { Segment = g.Key, Count = g.Count() })
            .ToListAsync();

        return result.ToDictionary(r => r.Segment, r => r.Count);
    }
}

