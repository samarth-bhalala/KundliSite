using KundliSite.Data;
using KundliSite.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KundliSite.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class PackagesController : Controller
{
    private readonly ApplicationDbContext _dbContext;

    public PackagesController(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IActionResult> Index()
    {
        var packages = await _dbContext.Packages.AsNoTracking()
            .OrderBy(package => package.Name)
            .ToListAsync();
        return View(packages);
    }

    public IActionResult Create() => View(new Package());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Description,Price,IsActive")] Package package)
    {
        if (!ModelState.IsValid)
        {
            return View(package);
        }

        _dbContext.Packages.Add(package);
        await _dbContext.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var package = await _dbContext.Packages.FindAsync(id);
        return package is null ? NotFound() : View(package);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Name,Description,Price,IsActive")] Package input)
    {
        input.Id = id;
        if (!ModelState.IsValid)
        {
            return View(input);
        }

        var package = await _dbContext.Packages.FindAsync(id);
        if (package is null)
        {
            return NotFound();
        }

        package.Name = input.Name;
        package.Description = input.Description;
        package.Price = input.Price;
        package.IsActive = input.IsActive;
        await _dbContext.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var package = await _dbContext.Packages.FindAsync(id);
        if (package is null)
        {
            return NotFound();
        }

        package.IsActive = false;
        await _dbContext.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
