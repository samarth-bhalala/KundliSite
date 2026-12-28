using System.ComponentModel.DataAnnotations;

namespace KundliSite.Models;

public class Order
{
    public int Id { get; set; }

    [Required, StringLength(450)]
    public string UserId { get; set; } = string.Empty;

    public int PackageId { get; set; }

    [Required, StringLength(100)]
    public string PackageName { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    [Required, StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(30)]
    public string Gender { get; set; } = string.Empty;

    public DateTime DateOfBirth { get; set; }

    public TimeSpan TimeOfBirth { get; set; }

    [Required, StringLength(150)]
    public string City { get; set; } = string.Empty;

    [Required, StringLength(150)]
    public string State { get; set; } = string.Empty;

    [Required, StringLength(150)]
    public string Country { get; set; } = string.Empty;

    [Required, StringLength(30)]
    public string Phone { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string Status { get; set; } = "Pending";

    [StringLength(100)]
    public string? RazorpayOrderId { get; set; }

    [StringLength(100)]
    public string? RazorpayPaymentId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? PaidAt { get; set; }

    [StringLength(255)]
    public string? PdfFileName { get; set; }

    public Package? Package { get; set; }
}
