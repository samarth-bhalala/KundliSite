namespace KundliSite.Models;

public class CheckoutViewModel
{
    public int OrderId { get; set; }
    public string RazorpayOrderId { get; set; } = string.Empty;
    public string KeyId { get; set; } = string.Empty;
    public long AmountInPaise { get; set; }
    public string PackageName { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
}
