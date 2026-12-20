using KleverFruitMVC.Data;
using KleverFruitMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KleverFruitMVC.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class StoresController : Controller
{
    private readonly AppDbContext _db;
    public StoresController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? city)
    {
        var q = _db.Stores.AsQueryable();
        if (!string.IsNullOrWhiteSpace(city)) q = q.Where(s => s.City == city);
        ViewBag.City = city;
        return View(await q.OrderBy(s => s.City).ThenBy(s => s.District).ToListAsync());
    }

    [HttpGet]
    public IActionResult Create() => View(new Store());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Store store)
    {
        if (!ModelState.IsValid) return View(store);
        _db.Stores.Add(store);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Đã thêm chi nhánh cửa hàng!";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var s = await _db.Stores.FindAsync(id);
        if (s == null) return NotFound();
        return View(s);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Store model)
    {
        if (!ModelState.IsValid) return View(model);
        var s = await _db.Stores.FindAsync(model.Id);
        if (s == null) return NotFound();

        s.Name = model.Name;
        s.City = model.City;
        s.District = model.District;
        s.Address = model.Address;
        s.Phone = model.Phone;
        s.IsActive = model.IsActive;
        await _db.SaveChangesAsync();
        TempData["Success"] = "Đã cập nhật chi nhánh!";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var s = await _db.Stores.FindAsync(id);
        if (s != null)
        {
            _db.Stores.Remove(s);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Đã xóa chi nhánh.";
        }
        return RedirectToAction(nameof(Index));
    }
}
