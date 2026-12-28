namespace KundliSite.Models;

public class AdminDashboardViewModel
{
    public int PaidOrders { get; set; }
    public int TodayOrders { get; set; }
    public decimal TotalIncome { get; set; }
    public int PendingPdfCount { get; set; }
    public string VapidPublicKey { get; set; } = string.Empty;
}
