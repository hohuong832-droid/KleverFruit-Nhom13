using KleverFruitMVC.Data;
using KleverFruitMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KleverFruitMVC.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class PostsController : Controller
{
    private readonly AppDbContext _db;
    private readonly IWebHostEnvironment _env;

    public PostsController(AppDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    public async Task<IActionResult> Index()
        => View(await _db.Posts.OrderByDescending(p => p.PublishedAt).ToListAsync());

    private async Task<string?> SaveImageAsync(IFormFile? file)
    {
        if (file == null || file.Length == 0) return null;
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!new[] { ".jpg", ".jpeg", ".png", ".webp" }.Contains(ext)) return null;
        var dir = Path.Combine(_env.WebRootPath, "uploads");
        Directory.CreateDirectory(dir);
        var name = $"post_{Guid.NewGuid():N}{ext}";
        using var fs = new FileStream(Path.Combine(dir, name), FileMode.Create);
        await file.CopyToAsync(fs);
        return $"/uploads/{name}";
    }

    [HttpGet]
    public IActionResult Create() => View(new Post());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Post model, IFormFile? imageFile)
    {
        if (string.IsNullOrWhiteSpace(model.Slug))
            model.Slug = model.Title.ToLower().Replace(" ", "-") + "-" + DateTime.Now.Ticks % 10000;
        ModelState.Remove("Slug");
        if (!ModelState.IsValid) return View(model);

        var uploaded = await SaveImageAsync(imageFile);
        if (uploaded != null) model.ImageUrl = uploaded;
        model.PublishedAt = DateTime.Now;

        _db.Posts.Add(model);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Đã đăng bài viết mới!";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var post = await _db.Posts.FindAsync(id);
        if (post == null) return NotFound();
        return View(post);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Post model, IFormFile? imageFile)
    {
        ModelState.Remove("Slug");
        if (!ModelState.IsValid) return View(model);
        var post = await _db.Posts.FindAsync(model.Id);
        if (post == null) return NotFound();

        var uploaded = await SaveImageAsync(imageFile);
        post.Title = model.Title;
        post.Summary = model.Summary;
        post.Content = model.Content;
        post.ImageUrl = uploaded ?? model.ImageUrl;
        post.IsFeatured = model.IsFeatured;
        await _db.SaveChangesAsync();
        TempData["Success"] = "Đã cập nhật bài viết!";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var post = await _db.Posts.FindAsync(id);
        if (post != null)
        {
            _db.Posts.Remove(post);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Đã xóa bài viết.";
        }
        return RedirectToAction(nameof(Index));
    }
}
