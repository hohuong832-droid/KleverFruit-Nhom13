using KleverFruitMVC.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KleverFruitMVC.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ReviewsController : Controller
{
    private readonly AppDbContext _db;
    public ReviewsController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
        => View(await _db.ProductReviews.Include(r => r.Product).OrderByDescending(r => r.CreatedAt).ToListAsync());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reply(int id, string adminReply)
    {
        var r = await _db.ProductReviews.FindAsync(id);
        if (r != null)
        {
            r.AdminReply = adminReply?.Trim();
            await _db.SaveChangesAsync();
            TempData["Success"] = "Đã gửi phản hồi đánh giá!";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleApprove(int id)
    {
        var r = await _db.ProductReviews.FindAsync(id);
        if (r != null)
        {
            r.IsApproved = !r.IsApproved;
            await _db.SaveChangesAsync();
            TempData["Success"] = r.IsApproved ? "Đã duyệt hiển thị đánh giá." : "Đã ẩn đánh giá.";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var r = await _db.ProductReviews.FindAsync(id);
        if (r != null)
        {
            _db.ProductReviews.Remove(r);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Đã xóa đánh giá.";
        }
        return RedirectToAction(nameof(Index));
    }
}
