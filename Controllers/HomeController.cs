using KleverFruitMVC.Data;
using KleverFruitMVC.Models;
using KleverFruitMVC.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KleverFruitMVC.Controllers;

public class HomeController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var all = await db.Products.Include(p => p.Variants).Include(p => p.Origin).Include(p => p.Category)
            .Where(p => p.IsActive).OrderByDescending(p => p.Id).ToListAsync();
        var posts = await db.Posts.OrderByDescending(p => p.PublishedAt).ToListAsync();
        string[] storySlugs = ["klever-fruit-dong-hanh-quoc-khanh-hoa-ky", "tu-aomori-den-klever-fruit", "hanh-trinh-nho-mau-don-han-quoc", "cam-ket-bao-bi-giao-hang-2h"];

        var seasonal = all.Where(p => !p.IsGift && p.Category?.CategoryType == "Product").Take(8).ToList();
        if (seasonal.Count < 8)
            seasonal.AddRange(all.Where(p => seasonal.All(x => x.Id != p.Id)).Take(8 - seasonal.Count));

        return View(new HomeViewModel
        {
            BestSellers = all.Where(p => p.IsBestSeller).Take(5).ToList(),
            GiftProducts = all.Where(p => p.IsGift).Take(8).ToList(),
            SeasonalProducts = seasonal,
            DailyProducts = all.Where(p => p.Category?.CategoryType == "Daily").Take(8).ToList(),
            Categories = await db.Categories.OrderBy(c => c.DisplayOrder).ToListAsync(),
            Origins = await db.Origins.OrderBy(o => o.Name).ToListAsync(),
            FeaturedPosts = posts.Take(4).ToList(),
            StoryPosts = posts.Where(p => storySlugs.Contains(p.Slug)).Take(4).ToList(),
            Stores = await db.Stores.Where(s => s.IsActive).ToListAsync(),
            Banners = await db.Banners.Where(b => b.IsActive).OrderBy(b => b.DisplayOrder).ToListAsync()
        });
    }

    [HttpGet]
    public async Task<IActionResult> TabProducts(string section = "product", string? filter = "")
    {
        var all = await db.Products.Include(p => p.Variants).Include(p => p.Origin).Include(p => p.Category)
            .Where(p => p.IsActive).OrderByDescending(p => p.Id).ToListAsync();

        var terms = (filter ?? "").Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(t => t.ToLower()).ToArray();

        IEnumerable<Product> pool = section switch
        {
            "gift" => all.Where(p => p.IsGift),
            "daily" => all.Where(p => p.Category?.CategoryType == "Daily"),
            _ when terms.Contains("gift card") || terms.Contains("thẻ quà") || terms.Contains("quà") || terms.Contains("hộp") => all.Where(p => p.IsGift),
            _ when terms.Contains("đồ uống") || terms.Contains("nước ép") => all.Where(p => !p.IsGift),
            _ when terms.Contains("tiện lợi") || terms.Contains("cắt sẵn") => all.Where(p => !p.IsGift && !p.Name.Contains("Vitamin")),
            _ => all.Where(p => !p.IsGift && p.Category?.CategoryType != "Daily")
        };

        if (terms.Length > 0)
        {
            pool = pool.Where(p =>
            {
                var hay = $"{p.Name} {p.Category?.Name} {p.Origin?.Name} {p.ShortDescription}".ToLower();
                return terms.Any(t => hay.Contains(t));
            });
        }

        var items = pool.Take(8).ToList();
        if (terms.Length == 0 && section == "product" && items.Count < 8)
            items.AddRange(all.Where(p => items.All(x => x.Id != p.Id)).Take(8 - items.Count));

        return PartialView("_ProductGridItems", items);
    }

    public async Task<IActionResult> Stores(string? city)
    {
        var q = db.Stores.Where(s => s.IsActive);
        if (!string.IsNullOrWhiteSpace(city)) q = q.Where(s => s.City == city);
        ViewBag.SelectedCity = city;
        return View(await q.OrderBy(s => s.City).ThenBy(s => s.District).ToListAsync());
    }

    [HttpPost]
    public async Task<IActionResult> SetStore(int storeId, string? returnUrl)
    {
        if (await db.Stores.FindAsync(storeId) is { } s)
        {
            HttpContext.Session.SetInt32("SelectedStoreId", s.Id);
            HttpContext.Session.SetString("SelectedStoreName", s.Name);
            HttpContext.Session.SetString("SelectedCity", s.City);
        }
        return LocalRedirect(string.IsNullOrWhiteSpace(returnUrl) ? "/" : returnUrl);
    }

    [HttpPost]
    public async Task<IActionResult> SetCity(string city, string? returnUrl)
    {
        if (await db.Stores.FirstOrDefaultAsync(s => s.IsActive && s.City == city) is { } s)
        {
            HttpContext.Session.SetInt32("SelectedStoreId", s.Id);
            HttpContext.Session.SetString("SelectedStoreName", s.Name);
        }
        HttpContext.Session.SetString("SelectedCity", city);
        HttpContext.Session.SetString("RegionPicked", "1");
        return LocalRedirect(string.IsNullOrWhiteSpace(returnUrl) ? "/" : returnUrl);
    }

    public async Task<IActionResult> News() => View(await db.Posts.OrderByDescending(p => p.PublishedAt).ToListAsync());
    public async Task<IActionResult> PostDetail(int id) => await db.Posts.FindAsync(id) is { } p ? View(p) : NotFound();

    [HttpPost]
    public async Task<IActionResult> SendFeedback(string name, string email, string phone, string content)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(content))
            return Json(new { success = false, message = "Vui lòng nhập tên và nội dung góp ý." });
        db.ChatMessages.Add(new ChatMessage
        {
            SenderName = $"{name.Trim()} ({phone?.Trim()} | {email?.Trim()})",
            CustomerMessage = $"[Góp ý] {content.Trim()}",
            BotReply = "Đã tiếp nhận góp ý của khách hàng.",
            IsResolved = false, CreatedAt = DateTime.Now
        });
        await db.SaveChangesAsync();
        return Json(new { success = true, message = "Cảm ơn bạn đã gửi góp ý! Klever Fruit đã ghi nhận và sẽ phản hồi sớm nhất." });
    }
}
