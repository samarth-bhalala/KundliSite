namespace KundliSite.Models;

public class AdminOrderListViewModel
{
    public IReadOnlyList<Order> Orders { get; set; } = [];
    public string? Search { get; set; }
    public string? Status { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public int Page { get; set; }
    public int TotalPages { get; set; }
}
