using KleverFruitMVC.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KleverFruitMVC.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ChatsController : Controller
{
    private readonly AppDbContext _db;
    public ChatsController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? filter)
    {
        var q = _db.ChatMessages.AsQueryable();
        if (filter == "pending") q = q.Where(c => !c.IsResolved);
        else if (filter == "resolved") q = q.Where(c => c.IsResolved);

        ViewBag.Filter = filter;
        return View(await q.OrderByDescending(c => c.CreatedAt).ToListAsync());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reply(int id, string adminReply)
    {
        var c = await _db.ChatMessages.FindAsync(id);
        if (c != null)
        {
            c.AdminReply = adminReply?.Trim();
            c.IsResolved = true;
            c.RepliedAt = DateTime.Now;
            await _db.SaveChangesAsync();
            TempData["Success"] = "Đã lưu phản hồi hỗ trợ khách hàng!";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleResolve(int id)
    {
        var c = await _db.ChatMessages.FindAsync(id);
        if (c != null)
        {
            c.IsResolved = !c.IsResolved;
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var c = await _db.ChatMessages.FindAsync(id);
        if (c != null)
        {
            _db.ChatMessages.Remove(c);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Đã xóa tin nhắn.";
        }
        return RedirectToAction(nameof(Index));
    }
}
