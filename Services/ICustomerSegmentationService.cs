using PastaneAnalytics.Models;

namespace PastaneAnalytics.Services;

public interface ICustomerSegmentationService
{
    Task CalculateLoyaltyScoresAsync();
    Task SegmentCustomersAsync();
    Task<List<Customer>> GetCustomersBySegmentAsync(string segment);
    Task<Dictionary<string, int>> GetSegmentDistributionAsync();
}

