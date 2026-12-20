using KleverFruitMVC.Data;
using KleverFruitMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KleverFruitMVC.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class OriginsController : Controller
{
    private readonly AppDbContext _db;
    public OriginsController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
        => View(await _db.Origins.Include(o => o.Products).OrderBy(o => o.Name).ToListAsync());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string name, string code)
    {
        if (!string.IsNullOrWhiteSpace(name))
        {
            _db.Origins.Add(new Origin { Name = name.Trim(), Code = (code ?? "").Trim().ToUpper() });
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Đã thêm xuất xứ '{name}'!";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var o = await _db.Origins.Include(x => x.Products).FirstOrDefaultAsync(x => x.Id == id);
        if (o != null && !o.Products.Any())
        {
            _db.Origins.Remove(o);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Đã xóa xuất xứ.";
        }
        else
        {
            TempData["Error"] = "Không thể xóa xuất xứ đang gắn với sản phẩm.";
        }
        return RedirectToAction(nameof(Index));
    }
}
