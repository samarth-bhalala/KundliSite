using System.Diagnostics;
using System.Security.Claims;
using System.Text.Json;
using KundliSite.Data;
using KundliSite.Models;
using KundliSite.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KundliSite.Controllers;

public class HomeController : Controller
{
    private const string PendingKundliFormKey = "PendingKundliForm";
    private readonly ILogger<HomeController> _logger;
    private readonly ApplicationDbContext _dbContext;
    private readonly NotificationService _notificationService;

    public HomeController(ILogger<HomeController> logger, ApplicationDbContext dbContext, NotificationService notificationService)
    {
        _logger = logger;
        _dbContext = dbContext;
        _notificationService = notificationService;
    }

    public async Task<IActionResult> Index()
    {
        await LoadPackagesAsync();
        return View(new KundliOrderFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateOrder(KundliOrderFormViewModel form)
    {
        if (!ModelState.IsValid)
        {
            await LoadPackagesAsync();
            return View("Index", form);
        }

        if (User.Identity?.IsAuthenticated != true)
        {
            TempData[PendingKundliFormKey] = JsonSerializer.Serialize(form);
            var returnUrl = Url.Action(nameof(ResumeOrder), "Home");
            return RedirectToPage("/Account/Login", new { area = "Identity", returnUrl });
        }

        return await SavePendingOrderAsync(form);
    }

    [Authorize]
    public async Task<IActionResult> ResumeOrder()
    {
        var serializedForm = TempData.Peek(PendingKundliFormKey) as string;
        if (string.IsNullOrWhiteSpace(serializedForm))
        {
            return RedirectToAction(nameof(Index));
        }

        var form = JsonSerializer.Deserialize<KundliOrderFormViewModel>(serializedForm);
        if (form is null || !await _dbContext.Packages.AnyAsync(package => package.Id == form.PackageId && package.IsActive))
        {
            TempData.Remove(PendingKundliFormKey);
            return RedirectToAction(nameof(Index));
        }

        ViewBag.Package = await _dbContext.Packages.AsNoTracking()
            .SingleAsync(package => package.Id == form.PackageId && package.IsActive);
        return View(form);
    }

    [Authorize]
    public async Task<IActionResult> MyOrders()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var orders = await _dbContext.Orders.AsNoTracking()
            .Where(order => order.UserId == userId)
            .OrderByDescending(order => order.CreatedAt)
            .ToListAsync();
        return View(orders);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult OtherServices() => View();

    public IActionResult AboutUs() => View();

    public IActionResult Terms() => View();

    public IActionResult RefundPolicy() => View();

    [HttpGet]
    public IActionResult ContactUs() => View(new ContactFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ContactUs(ContactFormViewModel form)
    {
        if (!ModelState.IsValid)
        {
            return View(form);
        }

        if (!await _notificationService.SendContactEmailAsync(form))
        {
            ModelState.AddModelError(string.Empty, "Your message could not be sent. Please try again later.");
            return View(form);
        }

        TempData["ContactSuccess"] = "Your message was sent to the site administrator.";
        return RedirectToAction(nameof(ContactUs));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    private async Task<IActionResult> SavePendingOrderAsync(KundliOrderFormViewModel form)
    {
        var package = await _dbContext.Packages
            .SingleOrDefaultAsync(item => item.Id == form.PackageId && item.IsActive);
        if (package is null)
        {
            ModelState.AddModelError(nameof(form.PackageId), "The selected package is unavailable. Please choose another package.");
            await LoadPackagesAsync();
            return View("Index", form);
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Challenge();
        }

        _dbContext.Orders.Add(new Order
        {
            UserId = userId,
            PackageId = package.Id,
            PackageName = package.Name,
            Amount = package.Price,
            Name = form.Name,
            Gender = form.Gender,
            DateOfBirth = form.DateOfBirth!.Value,
            TimeOfBirth = form.TimeOfBirth!.Value,
            City = form.City,
            State = form.State,
            Country = form.Country,
            Phone = form.Phone,
            Email = form.Email,
            Status = "Pending",
            CreatedAt = DateTime.UtcNow
        });
        await _dbContext.SaveChangesAsync();

        TempData.Remove(PendingKundliFormKey);
        TempData["OrderCreated"] = "Your order has been saved. It is pending payment.";
        return RedirectToAction(nameof(MyOrders));
    }

    private async Task LoadPackagesAsync()
    {
        ViewBag.Packages = await _dbContext.Packages.AsNoTracking()
            .Where(package => package.IsActive)
            .OrderBy(package => package.Price)
            .ToListAsync();
    }
}
