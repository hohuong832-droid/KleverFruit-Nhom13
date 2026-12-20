using KleverFruitMVC.Data;
using KleverFruitMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KleverFruitMVC.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class InventoryController : Controller
{
    private readonly AppDbContext _db;
    public InventoryController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        ViewBag.Variants = await _db.ProductVariants.Include(v => v.Product).OrderBy(v => v.Product!.Name).ToListAsync();
        var logs = await _db.InventoryLogs.OrderByDescending(l => l.CreatedAt).Take(100).ToListAsync();
        return View(logs);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> QuickStock(int variantId, int changeQuantity, string? reason)
    {
        var v = await _db.ProductVariants.Include(x => x.Product).FirstOrDefaultAsync(x => x.Id == variantId);
        if (v != null && changeQuantity != 0)
        {
            v.StockQuantity = Math.Max(0, v.StockQuantity + changeQuantity);
            _db.InventoryLogs.Add(new InventoryLog
            {
                ProductVariantId = v.Id,
                ProductName = v.Product?.Name ?? "",
                VariantName = v.WeightOrSize,
                ChangeQuantity = changeQuantity,
                StockAfter = v.StockQuantity,
                Reason = string.IsNullOrWhiteSpace(reason) ? (changeQuantity > 0 ? "Nhập kho mới" : "Xuất hủy / Điều chỉnh") : reason.Trim(),
                CreatedBy = User.Identity?.Name ?? "Admin",
                CreatedAt = DateTime.Now
            });
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Đã cập nhật kho cho {v.Product?.Name} ({v.WeightOrSize}) → Tồn hiện tại: {v.StockQuantity}";
        }
        return RedirectToAction(nameof(Index));
    }
}
