using System.Text;
using KleverFruitMVC.Data;
using KleverFruitMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KleverFruitMVC.Areas.Admin.Controllers;

[Area("Admin"), Authorize(Roles = "Admin")]
public class OrdersController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? status, string? keyword)
    {
        var all = await db.Orders.Include(o => o.Store).Include(o => o.OrderItems).OrderByDescending(o => o.CreatedAt).ToListAsync();
        ViewBag.CountAll = all.Count;
        ViewBag.CountPending = all.Count(o => o.Status == "Pending");
        ViewBag.CountConfirmed = all.Count(o => o.Status == "Confirmed");
        ViewBag.CountShipping = all.Count(o => o.Status == "Shipping");
        ViewBag.CountCompleted = all.Count(o => o.Status == "Completed");
        ViewBag.CountCancelled = all.Count(o => o.Status == "Cancelled");

        IEnumerable<Order> q = string.IsNullOrWhiteSpace(status) ? all : all.Where(o => o.Status == status);
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var kw = keyword.Trim().ToLower();
            q = q.Where(o => o.OrderCode.ToLower().Contains(kw) || o.CustomerName.ToLower().Contains(kw) || o.Phone.Contains(kw));
        }
        ViewBag.CurrentStatus = status; ViewBag.Keyword = keyword;
        return View(q.ToList());
    }

    private Task<Order?> FindFullOrderAsync(int id) =>
        db.Orders.Include(o => o.OrderItems).Include(o => o.Store).FirstOrDefaultAsync(o => o.Id == id);

    public async Task<IActionResult> Details(int id) => await FindFullOrderAsync(id) is { } o ? View(o) : NotFound();
    public async Task<IActionResult> Print(int id) => await FindFullOrderAsync(id) is { } o ? View(o) : NotFound();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, string status, string? paymentStatus)
    {
        var order = await db.Orders.Include(o => o.OrderItems).FirstOrDefaultAsync(o => o.Id == id);
        if (order != null)
        {
            var wasCancelled = order.Status == "Cancelled";
            order.Status = status;

            // Tự động hoàn trả tồn kho & ghi Nhật ký kho khi Admin hủy đơn
            if (!wasCancelled && status == "Cancelled")
            {
                foreach (var item in order.OrderItems)
                {
                    if (await db.ProductVariants.FindAsync(item.ProductVariantId) is { } v)
                    {
                        v.StockQuantity += item.Quantity;
                        db.InventoryLogs.Add(new InventoryLog
                        {
                            ProductVariantId = v.Id, ProductName = item.ProductName, VariantName = item.VariantName,
                            ChangeQuantity = item.Quantity, StockAfter = v.StockQuantity,
                            Reason = $"Hoàn kho do hủy đơn {order.OrderCode}", CreatedBy = User.Identity?.Name ?? "Admin", CreatedAt = DateTime.Now
                        });
                    }
                }
            }
            if (!string.IsNullOrWhiteSpace(paymentStatus))
            {
                order.PaymentStatus = paymentStatus;
                if (paymentStatus == "Paid" && !order.PaidAt.HasValue) order.PaidAt = DateTime.Now;
            }
            await db.SaveChangesAsync();
            TempData["Success"] = !wasCancelled && status == "Cancelled"
                ? $"Đã hủy đơn {order.OrderCode} và tự động hoàn trả tồn kho!" : $"Đã cập nhật đơn hàng {order.OrderCode}!";
        }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> ExportCsv()
    {
        var orders = await db.Orders.Include(o => o.Store).OrderByDescending(o => o.CreatedAt).ToListAsync();
        var sb = new StringBuilder().AppendLine("MaDon,NgayDat,KhachHang,SoDienThoai,ChiNhanh,PhuongThucTT,TrangThaiTT,TrangThaiDon,TongTien");
        foreach (var o in orders)
            sb.AppendLine($"{o.OrderCode},{o.CreatedAt:yyyy-MM-dd HH:mm},{o.CustomerName.Replace(",", " ")},{o.Phone},{(o.Store?.Name ?? "").Replace(",", " ")},{o.PaymentMethod},{o.PaymentStatus},{o.Status},{o.TotalAmount}");
        var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
        return File(bytes, "text/csv; charset=utf-8", $"DonHang_KleverFruit_{DateTime.Now:yyyyMMdd}.csv");
    }
}
