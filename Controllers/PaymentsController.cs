using System.Security.Claims;
using System.Text;
using System.Text.Json;
using KundliSite.Data;
using KundliSite.Models;
using KundliSite.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KundliSite.Controllers;

[Route("Payments")]
public class PaymentsController : Controller
{
    private readonly ApplicationDbContext _dbContext;
    private readonly RazorpayService _razorpayService;
    private readonly ILogger<PaymentsController> _logger;

    public PaymentsController(
        ApplicationDbContext dbContext,
        RazorpayService razorpayService,
        ILogger<PaymentsController> logger)
    {
        _dbContext = dbContext;
        _razorpayService = razorpayService;
        _logger = logger;
    }

    [Authorize]
    [HttpPost("Begin/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BeginPayment(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var order = await _dbContext.Orders
            .SingleOrDefaultAsync(item => item.Id == id && item.UserId == userId);
        if (order is null)
        {
            return NotFound();
        }

        try
        {
            if (string.IsNullOrWhiteSpace(order.RazorpayOrderId))
            {
                var newRazorpayOrderId = await _razorpayService.CreateOrderAsync(order.Id, order.Amount);
                var saved = await _dbContext.Orders
                    .Where(item => item.Id == order.Id && item.Status == "Pending" && item.RazorpayOrderId == null)
                    .ExecuteUpdateAsync(updates => updates.SetProperty(item => item.RazorpayOrderId, newRazorpayOrderId));
                if (saved == 0)
                {
                    await _dbContext.Entry(order).ReloadAsync();
                }
                else
                {
                    order.RazorpayOrderId = newRazorpayOrderId;
                }
            }

            if (order.Status != "Pending")
            {
                return RedirectToAction("MyOrders", "Home");
            }
            if (string.IsNullOrWhiteSpace(order.RazorpayOrderId))
            {
                throw new InvalidOperationException("Could not assign a Razorpay order to this Pending order.");
            }

            return View("Checkout", new CheckoutViewModel
            {
                OrderId = order.Id,
                RazorpayOrderId = order.RazorpayOrderId,
                KeyId = _razorpayService.KeyId,
                AmountInPaise = RazorpayService.ConvertToPaise(order.Amount),
                PackageName = order.PackageName,
                CustomerName = order.Name,
                Email = order.Email,
                Phone = order.Phone
            });
        }
        catch (InvalidOperationException exception) when (exception.Message.StartsWith("Configure Razorpay:", StringComparison.Ordinal))
        {
            _logger.LogWarning(exception, "Razorpay is not configured for order {OrderId}.", order.Id);
            TempData["PaymentError"] = "Online payments are not configured. Set Razorpay:KeyId and Razorpay:KeySecret in User Secrets, then restart the app.";
            return RedirectToAction("MyOrders", "Home");
        }
        catch (Exception exception) when (exception is HttpRequestException or InvalidOperationException)
        {
            _logger.LogError(exception, "Unable to start Razorpay checkout for order {OrderId}.", order.Id);
            TempData["PaymentError"] = "Payment could not be started. Please check the Razorpay configuration and try again.";
            return RedirectToAction("MyOrders", "Home");
        }
    }

    [Authorize]
    [HttpPost("Verify")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> VerifyPayment(
        [FromForm] int orderId,
        [FromForm(Name = "razorpay_order_id")] string? razorpayOrderId,
        [FromForm(Name = "razorpay_payment_id")] string? razorpayPaymentId,
        [FromForm(Name = "razorpay_signature")] string? razorpaySignature)
    {
        if (string.IsNullOrWhiteSpace(razorpayOrderId) ||
            string.IsNullOrWhiteSpace(razorpayPaymentId) ||
            string.IsNullOrWhiteSpace(razorpaySignature))
        {
            return BadRequest();
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var order = await _dbContext.Orders.SingleOrDefaultAsync(item =>
            item.Id == orderId && item.UserId == userId && item.RazorpayOrderId == razorpayOrderId);
        if (order is null)
        {
            return NotFound();
        }

        if (!_razorpayService.VerifyCheckoutSignature(razorpayOrderId, razorpayPaymentId, razorpaySignature))
        {
            _logger.LogWarning("Invalid Razorpay Checkout signature for order {OrderId}.", orderId);
            return BadRequest("Payment verification failed.");
        }

        var markedPaid = await _razorpayService.MarkPaidAsync(razorpayOrderId, razorpayPaymentId);
        if (!markedPaid)
        {
            await _dbContext.Entry(order).ReloadAsync();
            if (!(order.Status == "Paid" && order.RazorpayPaymentId == razorpayPaymentId))
            {
                return Conflict("This order could not be marked as paid.");
            }
        }

        TempData["OrderCreated"] = "Payment received. Your order is being processed.";
        return RedirectToAction("MyOrders", "Home");
    }

    [AllowAnonymous]
    [HttpPost("Webhook")]
    [IgnoreAntiforgeryToken]
    [RequestSizeLimit(65536)]
    public async Task<IActionResult> Webhook()
    {
        await using var memoryStream = new MemoryStream();
        await Request.Body.CopyToAsync(memoryStream);
        var rawBody = memoryStream.ToArray();
        var signature = Request.Headers["X-Razorpay-Signature"].ToString();
        if (!_razorpayService.VerifyWebhookSignature(rawBody, signature))
        {
            _logger.LogWarning("Rejected Razorpay webhook with an invalid signature.");
            return Unauthorized();
        }

        try
        {
            using var document = JsonDocument.Parse(rawBody);
            var root = document.RootElement;
            if (!root.TryGetProperty("event", out var eventElement) || eventElement.GetString() != "order.paid")
            {
                return Ok();
            }

            if (!root.TryGetProperty("payload", out var payload) ||
                !payload.TryGetProperty("payment", out var payment) ||
                !payment.TryGetProperty("entity", out var entity) ||
                !TryGetString(entity, "order_id", out var razorpayOrderId) ||
                !TryGetString(entity, "id", out var razorpayPaymentId) ||
                !TryGetString(entity, "currency", out var currency) ||
                currency != "INR" ||
                !entity.TryGetProperty("amount", out var amountElement) ||
                !amountElement.TryGetInt64(out var paymentAmountInPaise))
            {
                return BadRequest();
            }

            await _razorpayService.MarkPaidAsync(razorpayOrderId, razorpayPaymentId, paymentAmountInPaise);
            return Ok();
        }
        catch (JsonException)
        {
            return BadRequest();
        }
        catch (InvalidOperationException)
        {
            return BadRequest();
        }
    }

    private static bool TryGetString(JsonElement element, string propertyName, out string value)
    {
        value = string.Empty;
        if (!element.TryGetProperty(propertyName, out var property) || property.ValueKind != JsonValueKind.String)
        {
            return false;
        }

        value = property.GetString() ?? string.Empty;
        return !string.IsNullOrWhiteSpace(value);
    }
}
