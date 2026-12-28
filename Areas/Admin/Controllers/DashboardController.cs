using System.Security.Claims;
using KundliSite.Data;
using KundliSite.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KundliSite.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IConfiguration _configuration;

    public DashboardController(ApplicationDbContext dbContext, IConfiguration configuration)
    {
        _dbContext = dbContext;
        _configuration = configuration;
    }

    public async Task<IActionResult> Index()
    {
        var paidStatuses = new[] { "Paid", "Completed" };
        var today = DateTime.UtcNow.Date;
        var viewModel = new AdminDashboardViewModel
        {
            PaidOrders = await _dbContext.Orders.CountAsync(order => paidStatuses.Contains(order.Status)),
            TodayOrders = await _dbContext.Orders.CountAsync(order => order.CreatedAt >= today && order.CreatedAt < today.AddDays(1)),
            TotalIncome = await _dbContext.Orders
                .Where(order => paidStatuses.Contains(order.Status))
                .Select(order => (decimal?)order.Amount)
                .SumAsync() ?? 0m,
            PendingPdfCount = await _dbContext.Orders.CountAsync(order => order.Status == "Paid" && order.PdfFileName == null),
            VapidPublicKey = _configuration["Vapid:PublicKey"] ?? string.Empty
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Subscribe([FromBody] PushSubscriptionRequest request)
    {
        if (!ModelState.IsValid ||
            !Uri.TryCreate(request.Endpoint, UriKind.Absolute, out var endpoint) ||
            endpoint.Scheme != Uri.UriSchemeHttps)
        {
            return BadRequest();
        }

        var adminUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(adminUserId))
        {
            return Unauthorized();
        }

        var existing = await _dbContext.PushSubscriptions
            .SingleOrDefaultAsync(subscription => subscription.Endpoint == request.Endpoint);
        if (existing is null)
        {
            _dbContext.PushSubscriptions.Add(new PushSubscription
            {
                AdminUserId = adminUserId,
                Endpoint = request.Endpoint,
                P256dh = request.Keys.P256dh,
                Auth = request.Keys.Auth
            });
        }
        else
        {
            existing.AdminUserId = adminUserId;
            existing.P256dh = request.Keys.P256dh;
            existing.Auth = request.Keys.Auth;
        }

        await _dbContext.SaveChangesAsync();
        return Ok();
    }
}
