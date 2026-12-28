using System.Net;
using System.Text.Json;
using KundliSite.Data;
using KundliSite.Models;
using Microsoft.EntityFrameworkCore;
using MailKit.Security;
using MimeKit;
using WebPush;

namespace KundliSite.Services;

public class NotificationService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IConfiguration _configuration;
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(
        ApplicationDbContext dbContext,
        IConfiguration configuration,
        ILogger<NotificationService> logger)
    {
        _dbContext = dbContext;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task NotifyOrderPaidAsync(int orderId)
    {
        var order = await _dbContext.Orders.AsNoTracking().SingleOrDefaultAsync(item => item.Id == orderId);
        if (order is null)
        {
            _logger.LogWarning("Paid order {OrderId} was not found for notifications.", orderId);
            return;
        }

        var details = $"Order #{order.Id}\nPackage: {order.PackageName}\nAmount: ?{order.Amount:N2}\nName: {order.Name}\nGender: {order.Gender}\nDate of birth: {order.DateOfBirth:d}\nTime of birth: {order.TimeOfBirth}\nBirth place: {order.City}, {order.State}, {order.Country}\nPhone: {order.Phone}\nEmail: {order.Email}\nStatus: {order.Status}";
        var htmlDetails = $"<p><b>Order:</b> #{order.Id}</p><p><b>Package:</b> {Encode(order.PackageName)}</p><p><b>Amount:</b> ?{order.Amount:N2}</p><p><b>Name:</b> {Encode(order.Name)}</p><p><b>Gender:</b> {Encode(order.Gender)}</p><p><b>Date of birth:</b> {order.DateOfBirth:d}</p><p><b>Time of birth:</b> {Encode(order.TimeOfBirth.ToString())}</p><p><b>Birth place:</b> {Encode($"{order.City}, {order.State}, {order.Country}")}</p><p><b>Phone:</b> {Encode(order.Phone)}</p><p><b>Email:</b> {Encode(order.Email)}</p><p><b>Status:</b> {Encode(order.Status)}</p>";

        await TrySendEmailAsync(
            GetSetting("Smtp:OwnerEmail", "Smtp:AdminEmail"),
            $"Paid Kundli order #{order.Id}",
            $"<h2>Payment received</h2>{htmlDetails}",
            $"Payment received\n{details}",
            order.Id);
        await TrySendEmailAsync(
            order.Email,
            $"Payment received for order #{order.Id}",
            $"<p>Thank you. Your Kundli order payment has been received.</p>{htmlDetails}",
            $"Thank you. Your Kundli order payment has been received.\n{details}",
            order.Id);

        await SendAdminPushAsync(order);
    }

    public async Task SendCompletedOrderEmailAsync(int orderId)
    {
        var order = await _dbContext.Orders.AsNoTracking().SingleOrDefaultAsync(item => item.Id == orderId);
        if (order is null)
        {
            _logger.LogWarning("Completed order {OrderId} was not found for email notification.", orderId);
            return;
        }

        await TrySendEmailAsync(
            order.Email,
            $"Your Kundli order #{order.Id} is ready",
            $"<p>Your Kundli order for <b>{Encode(order.PackageName)}</b> is complete. Sign in to download your report.</p>",
            $"Your Kundli order #{order.Id} is complete. Sign in to download your report.",
            order.Id);
    }

    public Task<bool> SendContactEmailAsync(ContactFormViewModel form)
    {
        var htmlBody = $"<h2>Website contact message</h2><p><b>Name:</b> {Encode(form.Name)}</p><p><b>Email:</b> {Encode(form.Email)}</p><p><b>Subject:</b> {Encode(form.Subject)}</p><p>{Encode(form.Message).Replace("\\r\\n", "<br />").Replace("\\n", "<br />")}</p>";
        var textBody = $"Website contact message\\nName: {form.Name}\\nEmail: {form.Email}\\nSubject: {form.Subject}\\n\\n{form.Message}";
        return TrySendEmailAsync(GetSetting("Smtp:OwnerEmail", "Smtp:AdminEmail"), "Website contact form message", htmlBody, textBody, null);
    }

    private async Task<bool> TrySendEmailAsync(string? recipient, string subject, string htmlBody, string textBody, int? orderId)
    {
        try
        {
            var host = RequiredSetting("Smtp:Host");
            var portValue = RequiredSetting("Smtp:Port");
            if (!int.TryParse(portValue, out var port) || port is < 1 or > 65535)
            {
                throw new InvalidOperationException("Smtp:Port must be a valid TCP port.");
            }

            var username = RequiredSetting("Smtp:Username", "Smtp:User");
            var fromAddress = GetSetting("Smtp:From") ?? username;
            var password = RequiredSetting("Smtp:Password");
            if (host.Equals("smtp.gmail.com", StringComparison.OrdinalIgnoreCase))
            {
                password = password.Replace(" ", string.Empty, StringComparison.Ordinal);
            }
            if (string.IsNullOrWhiteSpace(recipient))
            {
                throw new InvalidOperationException("An email recipient is not configured.");
            }

            var message = new MimeMessage();
            message.From.Add(MailboxAddress.Parse(fromAddress));
            message.To.Add(MailboxAddress.Parse(recipient));
            message.Subject = subject;
            message.Body = new BodyBuilder { HtmlBody = htmlBody, TextBody = textBody }.ToMessageBody();

            using var client = new MailKit.Net.Smtp.SmtpClient();
            await client.ConnectAsync(host, port, SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(username, password);
            await client.SendAsync(new MailKit.Net.Smtp.SmtpSendRequest(message));
            await client.DisconnectAsync(true);
            return true;
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Email notification failed for order {OrderId}.", orderId);
            return false;
        }
    }

    private async Task SendAdminPushAsync(Order order)
    {
        var subject = _configuration["Vapid:Subject"];
        var publicKey = _configuration["Vapid:PublicKey"];
        var privateKey = _configuration["Vapid:PrivateKey"];
        if (string.IsNullOrWhiteSpace(subject) || string.IsNullOrWhiteSpace(publicKey) || string.IsNullOrWhiteSpace(privateKey))
        {
            _logger.LogWarning("Web Push is not configured; no notification was sent for order {OrderId}.", order.Id);
            return;
        }

        var subscriptions = await _dbContext.PushSubscriptions.AsNoTracking().ToListAsync();
        var client = new WebPushClient();
        var details = new VapidDetails(subject, publicKey, privateKey);
        var payload = JsonSerializer.Serialize(new
        {
            title = "Kundli payment received",
            body = $"Order #{order.Id} for {order.Name} has been paid.",
            url = "/Admin"
        });

        foreach (var subscription in subscriptions)
        {
            try
            {
                var pushSubscription = new WebPush.PushSubscription(subscription.Endpoint, subscription.P256dh, subscription.Auth);
                await client.SendNotificationAsync(pushSubscription, payload, details);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Web Push failed for subscription {SubscriptionId} on order {OrderId}.", subscription.Id, order.Id);
            }
        }
    }

    private string RequiredSetting(params string[] keys)
    {
        return GetSetting(keys) ?? throw new InvalidOperationException($"Configure one of {string.Join(", ", keys)} using user secrets or secure production configuration.");
    }

    private string? GetSetting(params string[] keys)
    {
        foreach (var key in keys)
        {
            if (!string.IsNullOrWhiteSpace(_configuration[key]))
            {
                return _configuration[key];
            }
        }

        return null;
    }

    private static string Encode(string value) => WebUtility.HtmlEncode(value);
}
