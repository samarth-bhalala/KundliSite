using KundliSite.Data;
using KundliSite.Models;
using KundliSite.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KundliSite.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class OrdersController : Controller
{
    private const int PageSize = 20;
    private const long MaximumPdfSize = 5 * 1024 * 1024;
    private readonly ApplicationDbContext _dbContext;
    private readonly IWebHostEnvironment _environment;
    private readonly NotificationService _notificationService;

    public OrdersController(
        ApplicationDbContext dbContext,
        IWebHostEnvironment environment,
        NotificationService notificationService)
    {
        _dbContext = dbContext;
        _environment = environment;
        _notificationService = notificationService;
    }

    public async Task<IActionResult> Index(string? search, string? status, DateTime? fromDate, DateTime? toDate, int page = 1)
    {
        var query = _dbContext.Orders.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            if (int.TryParse(search, out var orderId))
            {
                query = query.Where(order => order.Name.Contains(search) ||
                                             order.Email.Contains(search) ||
                                             order.Phone.Contains(search) ||
                                             order.PackageName.Contains(search) ||
                                             order.Id == orderId);
            }
            else
            {
                query = query.Where(order => order.Name.Contains(search) ||
                                             order.Email.Contains(search) ||
                                             order.Phone.Contains(search) ||
                                             order.PackageName.Contains(search));
            }
        }

        var validStatuses = new[] { "Pending", "Paid", "Completed" };
        if (!string.IsNullOrWhiteSpace(status) && validStatuses.Contains(status))
        {
            query = query.Where(order => order.Status == status);
        }

        if (fromDate.HasValue)
        {
            query = query.Where(order => order.CreatedAt >= fromDate.Value.Date);
        }
        if (toDate.HasValue)
        {
            var endExclusive = toDate.Value.Date.AddDays(1);
            query = query.Where(order => order.CreatedAt < endExclusive);
        }

        var totalCount = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)PageSize));
        page = Math.Clamp(page, 1, totalPages);
        var viewModel = new AdminOrderListViewModel
        {
            Search = search,
            Status = status,
            FromDate = fromDate,
            ToDate = toDate,
            Page = page,
            TotalPages = totalPages,
            Orders = await query.OrderByDescending(order => order.CreatedAt)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync()
        };

        return View(viewModel);
    }

    public async Task<IActionResult> Details(int id)
    {
        var order = await _dbContext.Orders.AsNoTracking().SingleOrDefaultAsync(item => item.Id == id);
        return order is null ? NotFound() : View(order);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(MaximumPdfSize + 1024 * 1024)]
    public async Task<IActionResult> UploadPdf(int id, IFormFile? pdfFile)
    {
        var order = await _dbContext.Orders.SingleOrDefaultAsync(item => item.Id == id);
        if (order is null)
        {
            return NotFound();
        }
        if (order.Status is not ("Paid" or "Completed"))
        {
            TempData["OrderError"] = "A report can only be uploaded for a paid order.";
            return RedirectToAction(nameof(Details), new { id });
        }
        if (pdfFile is null || pdfFile.Length == 0 || pdfFile.Length > MaximumPdfSize ||
            !string.Equals(Path.GetExtension(pdfFile.FileName), ".pdf", StringComparison.OrdinalIgnoreCase))
        {
            TempData["OrderError"] = "Select a PDF file no larger than 5 MB.";
            return RedirectToAction(nameof(Details), new { id });
        }

        var header = new byte[5];
        await using (var input = pdfFile.OpenReadStream())
        {
            var read = await input.ReadAsync(header);
            if (read != header.Length || !header.AsSpan().SequenceEqual("%PDF-"u8))
            {
                TempData["OrderError"] = "The uploaded file is not a valid PDF.";
                return RedirectToAction(nameof(Details), new { id });
            }
        }

        var pdfDirectory = Path.Combine(_environment.ContentRootPath, "App_Data", "pdfs");
        Directory.CreateDirectory(pdfDirectory);
        var fileName = $"{Guid.NewGuid():N}.pdf";
        var fullPath = Path.Combine(pdfDirectory, fileName);
        var previousFileName = order.PdfFileName;
        try
        {
            await using (var output = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            await using (var input = pdfFile.OpenReadStream())
            {
                await input.CopyToAsync(output);
            }

            order.PdfFileName = fileName;
            order.Status = "Completed";
            await _dbContext.SaveChangesAsync();
        }
        catch
        {
            System.IO.File.Delete(fullPath);
            throw;
        }

        if (!string.IsNullOrWhiteSpace(previousFileName) && Path.GetFileName(previousFileName) == previousFileName)
        {
            var oldPath = Path.Combine(pdfDirectory, previousFileName);
            if (System.IO.File.Exists(oldPath))
            {
                System.IO.File.Delete(oldPath);
            }
        }

        await _notificationService.SendCompletedOrderEmailAsync(order.Id);
        TempData["OrderMessage"] = "The PDF was uploaded and the customer was notified.";
        return RedirectToAction(nameof(Details), new { id });
    }
}
