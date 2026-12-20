using KleverFruitMVC.Data;
using KleverFruitMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KleverFruitMVC.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class CategoriesController : Controller
{
    private readonly AppDbContext _db;
    public CategoriesController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
        => View(await _db.Categories.Include(c => c.Products).OrderBy(c => c.DisplayOrder).ToListAsync());

    [HttpGet]
    public IActionResult Create() => View(new Category());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Category model)
    {
        if (string.IsNullOrWhiteSpace(model.Slug))
            model.Slug = model.Name.ToLower().Replace(" ", "-");
        ModelState.Remove("Slug");
        if (!ModelState.IsValid) return View(model);

        _db.Categories.Add(model);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Đã thêm danh mục mới!";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var cat = await _db.Categories.FindAsync(id);
        if (cat == null) return NotFound();
        return View(cat);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Category model)
    {
        ModelState.Remove("Slug");
        if (!ModelState.IsValid) return View(model);
        var cat = await _db.Categories.FindAsync(model.Id);
        if (cat == null) return NotFound();

        cat.Name = model.Name;
        cat.CategoryType = model.CategoryType;
        cat.DisplayOrder = model.DisplayOrder;
        if (!string.IsNullOrWhiteSpace(model.Slug)) cat.Slug = model.Slug;

        await _db.SaveChangesAsync();
        TempData["Success"] = "Đã cập nhật danh mục!";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var cat = await _db.Categories.Include(c => c.Products).FirstOrDefaultAsync(c => c.Id == id);
        if (cat != null && !cat.Products.Any())
        {
            _db.Categories.Remove(cat);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Đã xóa danh mục.";
        }
        else
        {
            TempData["Error"] = "Không thể xóa danh mục đang có sản phẩm.";
        }
        return RedirectToAction(nameof(Index));
    }
}
