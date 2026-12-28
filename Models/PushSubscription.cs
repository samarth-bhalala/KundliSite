using System.ComponentModel.DataAnnotations;

namespace KundliSite.Models;

public class PushSubscription
{
    public int Id { get; set; }

    [Required, StringLength(450)]
    public string AdminUserId { get; set; } = string.Empty;

    [Required, StringLength(2048)]
    public string Endpoint { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string P256dh { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string Auth { get; set; } = string.Empty;
}
