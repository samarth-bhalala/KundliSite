using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using KundliSite.Data;
using Microsoft.EntityFrameworkCore;
using KundliSite.Services;

namespace KundliSite.Services;

public class RazorpayService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ApplicationDbContext _dbContext;
    private readonly NotificationService _notificationService;
    private readonly ILogger<RazorpayService> _logger;

    public RazorpayService(
        HttpClient httpClient,
        IConfiguration configuration,
        ApplicationDbContext dbContext,
        NotificationService notificationService,
        ILogger<RazorpayService> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _dbContext = dbContext;
        _notificationService = notificationService;
        _logger = logger;
    }

    public string KeyId => RequiredSetting("Razorpay:KeyId");

    public async Task<string> CreateOrderAsync(int localOrderId, decimal amount)
    {
        var keyId = KeyId;
        var keySecret = RequiredSetting("Razorpay:KeySecret");
        var request = new HttpRequestMessage(HttpMethod.Post, "https://api.razorpay.com/v1/orders");
        var credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{keyId}:{keySecret}"));
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", credentials);
        request.Content = JsonContent.Create(new
        {
            amount = ConvertToPaise(amount),
            currency = "INR",
            receipt = $"kundli-{localOrderId}"
        });

        using (request)
        using (var response = await _httpClient.SendAsync(request))
        {
            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException($"Razorpay order creation failed with status {(int)response.StatusCode}.", null, response.StatusCode);
            }

            using var document = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
            if (!document.RootElement.TryGetProperty("id", out var idElement) || string.IsNullOrWhiteSpace(idElement.GetString()))
            {
                throw new InvalidOperationException("Razorpay returned an invalid order response.");
            }

            return idElement.GetString()!;
        }
    }

    public bool VerifyCheckoutSignature(string razorpayOrderId, string razorpayPaymentId, string signature)
    {
        var secret = RequiredSetting("Razorpay:KeySecret");
        return VerifyHmac(secret, $"{razorpayOrderId}|{razorpayPaymentId}", signature);
    }

    public bool VerifyWebhookSignature(byte[] rawBody, string signature)
    {
        var secret = _configuration["Razorpay:WebhookSecret"];
        return !string.IsNullOrWhiteSpace(secret) && VerifyHmac(secret, rawBody, signature);
    }

    public async Task<bool> MarkPaidAsync(string razorpayOrderId, string razorpayPaymentId, long? paymentAmountInPaise = null)
    {
        var localOrder = await _dbContext.Orders.AsNoTracking()
            .Where(order => order.RazorpayOrderId == razorpayOrderId)
            .Select(order => new { order.Id, order.Amount })
            .FirstOrDefaultAsync();
        if (localOrder is null ||
            (paymentAmountInPaise.HasValue && ConvertToPaise(localOrder.Amount) != paymentAmountInPaise.Value))
        {
            return false;
        }

        var paidAt = DateTime.UtcNow;
        var updatedCount = await _dbContext.Orders
            .Where(order => order.Id == localOrder.Id && order.RazorpayOrderId == razorpayOrderId && order.Status == "Pending")
            .ExecuteUpdateAsync(updates => updates
                .SetProperty(order => order.Status, "Paid")
                .SetProperty(order => order.RazorpayPaymentId, razorpayPaymentId)
                .SetProperty(order => order.PaidAt, paidAt));

        if (updatedCount != 1)
        {
            return false;
        }

        try
        {
            await _notificationService.NotifyOrderPaidAsync(localOrder.Id);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Notifications failed after order {OrderId} was marked Paid.", localOrder.Id);
        }

        return true;
    }

    public static long ConvertToPaise(decimal amount)
    {
        if (amount <= 0 || decimal.Round(amount, 2) != amount)
        {
            throw new InvalidOperationException("The order amount must be positive and have no more than two decimal places.");
        }

        return checked(decimal.ToInt64(amount * 100m));
    }

    private string RequiredSetting(string key)
    {
        return _configuration[key] is { Length: > 0 } value
            ? value
            : throw new InvalidOperationException($"Configure {key} using user secrets or secure production configuration.");
    }

    private static bool VerifyHmac(string secret, string content, string signature)
    {
        return VerifyHmac(secret, Encoding.UTF8.GetBytes(content), signature);
    }

    private static bool VerifyHmac(string secret, byte[] content, string signature)
    {
        if (string.IsNullOrWhiteSpace(signature))
        {
            return false;
        }

        try
        {
            var suppliedHash = Convert.FromHexString(signature.Trim());
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
            var expectedHash = hmac.ComputeHash(content);
            return suppliedHash.Length == expectedHash.Length && CryptographicOperations.FixedTimeEquals(suppliedHash, expectedHash);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
