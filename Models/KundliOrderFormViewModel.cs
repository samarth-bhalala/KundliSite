using System.ComponentModel.DataAnnotations;

namespace KundliSite.Models;

public class KundliOrderFormViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Select a package.")]
    public int PackageId { get; set; }

    [Required, StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required, RegularExpression("^(Male|Female|Other)$", ErrorMessage = "Select a valid gender.")]
    public string Gender { get; set; } = string.Empty;

    [Required, DataType(DataType.Date)]
    public DateTime? DateOfBirth { get; set; }

    [Required, DataType(DataType.Time)]
    public TimeSpan? TimeOfBirth { get; set; }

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
}
