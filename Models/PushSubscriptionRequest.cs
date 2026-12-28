using System.ComponentModel.DataAnnotations;

namespace KundliSite.Models;

public class PushSubscriptionRequest
{
    [Required, StringLength(2048)]
    public string Endpoint { get; set; } = string.Empty;

    [Required]
    public PushSubscriptionKeys Keys { get; set; } = new();
}

public class PushSubscriptionKeys
{
    [Required, StringLength(200)]
    public string P256dh { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string Auth { get; set; } = string.Empty;
}
