using KleverFruitMVC.Data;
using KleverFruitMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KleverFruitMVC.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class BannersController : Controller
{
    private readonly AppDbContext _db;
    private readonly IWebHostEnvironment _env;

    public BannersController(AppDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    public async Task<IActionResult> Index()
        => View(await _db.Banners.OrderBy(b => b.DisplayOrder).ToListAsync());

    private async Task<string?> SaveFileAsync(IFormFile? file)
    {
        if (file == null || file.Length == 0) return null;
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!new[] { ".jpg", ".jpeg", ".png", ".webp" }.Contains(ext)) return null;
        var dir = Path.Combine(_env.WebRootPath, "uploads");
        Directory.CreateDirectory(dir);
        var name = $"banner_{Guid.NewGuid():N}{ext}";
        using var fs = new FileStream(Path.Combine(dir, name), FileMode.Create);
        await file.CopyToAsync(fs);
        return $"/uploads/{name}";
    }

    [HttpGet]
    public IActionResult Create() => View(new Banner());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Banner model, IFormFile? imageFile)
    {
        var uploaded = await SaveFileAsync(imageFile);
        if (uploaded != null) model.ImageUrl = uploaded;
        if (string.IsNullOrWhiteSpace(model.ImageUrl))
            ModelState.AddModelError("ImageUrl", "Vui lòng tải ảnh hoặc nhập URL ảnh banner.");
        if (!ModelState.IsValid) return View(model);

        _db.Banners.Add(model);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Đã thêm Banner mới!";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var b = await _db.Banners.FindAsync(id);
        if (b == null) return NotFound();
        return View(b);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Banner model, IFormFile? imageFile)
    {
        var b = await _db.Banners.FindAsync(model.Id);
        if (b == null) return NotFound();
        var uploaded = await SaveFileAsync(imageFile);

        b.Title = model.Title;
        b.ImageUrl = uploaded ?? model.ImageUrl;
        b.LinkUrl = model.LinkUrl;
        b.DisplayOrder = model.DisplayOrder;
        b.IsActive = model.IsActive;
        await _db.SaveChangesAsync();
        TempData["Success"] = "Đã cập nhật Banner!";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var b = await _db.Banners.FindAsync(id);
        if (b != null)
        {
            b.IsActive = !b.IsActive;
            await _db.SaveChangesAsync();
            TempData["Success"] = b.IsActive ? "Đã bật hiển thị Banner." : "Đã ẩn Banner.";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var b = await _db.Banners.FindAsync(id);
        if (b != null)
        {
            _db.Banners.Remove(b);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Đã xóa Banner.";
        }
        return RedirectToAction(nameof(Index));
    }
}
