using System.Security.Claims;
using KundliSite.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KundliSite.Controllers;

[Authorize]
[Route("orders")]
public class OrderFilesController : Controller
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IWebHostEnvironment _environment;

    public OrderFilesController(ApplicationDbContext dbContext, IWebHostEnvironment environment)
    {
        _dbContext = dbContext;
        _environment = environment;
    }

    [HttpGet("{id:int}/pdf")]
    public async Task<IActionResult> DownloadPdf(int id)
    {
        var order = await _dbContext.Orders.AsNoTracking().SingleOrDefaultAsync(item => item.Id == id);
        if (order is null ||
            (order.UserId != User.FindFirstValue(ClaimTypes.NameIdentifier) && !User.IsInRole("Admin")))
        {
            return NotFound();
        }
        if (string.IsNullOrWhiteSpace(order.PdfFileName) || Path.GetFileName(order.PdfFileName) != order.PdfFileName)
        {
            return NotFound();
        }

        var pdfDirectory = Path.GetFullPath(Path.Combine(_environment.ContentRootPath, "App_Data", "pdfs"));
        var fullPath = Path.GetFullPath(Path.Combine(pdfDirectory, order.PdfFileName));
        if (!fullPath.StartsWith(pdfDirectory + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) ||
            !System.IO.File.Exists(fullPath))
        {
            return NotFound();
        }

        return PhysicalFile(fullPath, "application/pdf", $"Kundli-Order-{order.Id}.pdf");
    }
}
