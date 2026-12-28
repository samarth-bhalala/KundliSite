using System.ComponentModel.DataAnnotations;

namespace KundliSite.Models;

public class ContactFormViewModel
{
    [Required, StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(150)]
    public string Subject { get; set; } = string.Empty;

    [Required, StringLength(5000, MinimumLength = 10)]
    public string Message { get; set; } = string.Empty;
}
