using KleverFruitMVC.Data;
using KleverFruitMVC.Models;
using KleverFruitMVC.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KleverFruitMVC.Areas.Admin.Controllers;

[Area("Admin"), Authorize(Roles = "Admin")]
public class DashboardController(AppDbContext db, UserManager<ApplicationUser> userManager) : Controller
{
    public async Task<IActionResult> Index(DateTime? fromDate, DateTime? toDate)
    {
        var q = db.Orders.Include(o => o.Store).Include(o => o.OrderItems).AsQueryable();
        if (fromDate.HasValue) q = q.Where(o => o.CreatedAt >= fromDate.Value.Date);
        if (toDate.HasValue) q = q.Where(o => o.CreatedAt < toDate.Value.Date.AddDays(1));

        var orders = await q.OrderByDescending(o => o.CreatedAt).ToListAsync();
        var valid = orders.Where(o => o.Status != "Cancelled").ToList();

        List<string> labels; List<decimal> values;
        if (fromDate.HasValue && toDate.HasValue && (toDate.Value.Date - fromDate.Value.Date).TotalDays <= 31)
        {
            var days = Enumerable.Range(0, (int)(toDate.Value.Date - fromDate.Value.Date).TotalDays + 1).Select(d => fromDate.Value.Date.AddDays(d)).ToList();
            labels = days.Select(d => d.ToString("dd/MM")).ToList();
            values = days.Select(d => valid.Where(o => o.CreatedAt.Date == d).Sum(o => o.TotalAmount)).ToList();
        }
        else
        {
            var months = Enumerable.Range(0, 6).Select(i => DateTime.Now.AddMonths(-5 + i)).ToList();
            labels = months.Select(m => m.ToString("MM/yyyy")).ToList();
            values = months.Select(m => valid.Where(o => o.CreatedAt.Year == m.Year && o.CreatedAt.Month == m.Month).Sum(o => o.TotalAmount)).ToList();
        }

        (string Key, string Label)[] statusMap = [("Pending", "Chờ xác nhận"), ("Confirmed", "Đã xác nhận"), ("Shipping", "Đang giao"), ("Completed", "Hoàn thành"), ("Cancelled", "Đã hủy")];

        return View(new AdminDashboardViewModel
        {
            TotalProducts = await db.Products.CountAsync(),
            LowStockCount = await db.ProductVariants.CountAsync(v => v.StockQuantity <= 15),
            TotalOrders = orders.Count, PendingOrders = orders.Count(o => o.Status == "Pending"),
            CompletedOrders = orders.Count(o => o.Status == "Completed"), TotalCustomers = await userManager.Users.CountAsync(),
            TotalRevenue = valid.Sum(o => o.TotalAmount), PaidRevenue = valid.Where(o => o.PaymentStatus == "Paid").Sum(o => o.TotalAmount),
            TotalStores = await db.Stores.CountAsync(), TotalPosts = await db.Posts.CountAsync(),
            UnresolvedChats = await db.ChatMessages.CountAsync(c => !c.IsResolved), TotalReviews = await db.ProductReviews.CountAsync(),
            FromDate = fromDate, ToDate = toDate, RecentOrders = orders.Take(7).ToList(),
            LowStockVariants = await db.ProductVariants.Include(v => v.Product).Where(v => v.StockQuantity <= 15).OrderBy(v => v.StockQuantity).Take(6).ToListAsync(),
            TopProducts = valid.SelectMany(o => o.OrderItems).GroupBy(i => new { i.ProductId, i.ProductName })
                .Select(g => new TopProductStat { ProductId = g.Key.ProductId, ProductName = g.Key.ProductName, TotalSold = g.Sum(x => x.Quantity), TotalRevenue = g.Sum(x => x.UnitPrice * x.Quantity) })
                .OrderByDescending(x => x.TotalRevenue).Take(5).ToList(),
            ChartLabels = labels, ChartValues = values,
            StatusLabels = statusMap.Select(s => s.Label).ToList(),
            StatusCounts = statusMap.Select(s => orders.Count(o => o.Status == s.Key)).ToList()
        });
    }
}
