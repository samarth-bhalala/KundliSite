using System.ComponentModel.DataAnnotations;

namespace KundliSite.Models;

public class Package
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "9999999999999999.99")]
    public decimal Price { get; set; }

    public bool IsActive { get; set; } = true;
}
