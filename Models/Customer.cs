namespace PastaneAnalytics.Models;

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateTime FirstPurchaseDate { get; set; }
    public DateTime LastPurchaseDate { get; set; }
    public int TotalPurchases { get; set; }
    public decimal TotalSpent { get; set; }
    public string CustomerSegment { get; set; } = "Bronze"; // Bronze, Silver, Gold, Platinum
    public int LoyaltyScore { get; set; } // 0-100
    public List<Sale> Sales { get; set; } = new();
}

