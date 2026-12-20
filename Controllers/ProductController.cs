using KleverFruitMVC.Data;
using KleverFruitMVC.Models;
using KleverFruitMVC.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KleverFruitMVC.Controllers;

public class ProductController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? keyword, int? categoryId, int? originId, string? priceRange, string? sortBy, string? type)
    {
        var q = db.Products.Include(p => p.Category).Include(p => p.Origin).Include(p => p.Variants).Where(p => p.IsActive).AsQueryable();
        string title = "Tất cả sản phẩm";

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var kw = keyword.Trim().ToLower();
            q = q.Where(p => p.Name.ToLower().Contains(kw) || (p.ShortDescription != null && p.ShortDescription.ToLower().Contains(kw)));
            title = $"Kết quả tìm kiếm: '{keyword}'";
        }
        if (type == "gift") { q = q.Where(p => p.IsGift); title = "Quà Tặng Trái Cây Cao Cấp"; }
        else if (type == "daily") { q = q.Where(p => p.Category != null && p.Category.CategoryType == "Daily"); title = "Trái Cây Tươi Hàng Ngày"; }
        else if (type == "bestseller") { q = q.Where(p => p.IsBestSeller); title = "Sản Phẩm Best Seller"; }

        if (categoryId.HasValue)
        {
            q = q.Where(p => p.CategoryId == categoryId.Value);
            if (await db.Categories.FindAsync(categoryId.Value) is { } cat) title = cat.Name;
        }
        if (originId.HasValue) q = q.Where(p => p.OriginId == originId.Value);

        var list = await q.ToListAsync();
        list = priceRange switch
        {
            "under-500k" => list.Where(p => p.MinPrice < 500_000).ToList(),
            "500k-1m" => list.Where(p => p.MinPrice is >= 500_000 and <= 1_000_000).ToList(),
            "1m-2.5m" => list.Where(p => p.MinPrice is > 1_000_000 and <= 2_500_000).ToList(),
            "over-2.5m" => list.Where(p => p.MinPrice > 2_500_000).ToList(),
            _ => list
        };
        list = sortBy switch
        {
            "price-asc" => list.OrderBy(p => p.MinPrice).ToList(),
            "price-desc" => list.OrderByDescending(p => p.MinPrice).ToList(),
            _ => list.OrderByDescending(p => p.IsBestSeller).ThenByDescending(p => p.Id).ToList()
        };

        return View(new ProductFilterViewModel
        {
            Keyword = keyword, CategoryId = categoryId, OriginId = originId, PriceRange = priceRange, SortBy = sortBy, Type = type,
            Products = list, Categories = await db.Categories.OrderBy(c => c.DisplayOrder).ToListAsync(),
            Origins = await db.Origins.OrderBy(o => o.Name).ToListAsync(), CurrentTitle = title
        });
    }

    public async Task<IActionResult> Details(int id)
    {
        var p = await db.Products.Include(x => x.Category).Include(x => x.Origin).Include(x => x.Variants).FirstOrDefaultAsync(x => x.Id == id && x.IsActive);
        if (p == null) return NotFound();
        ViewBag.RelatedProducts = await db.Products.Include(x => x.Variants).Include(x => x.Origin).Where(x => x.IsActive && x.Id != id && x.CategoryId == p.CategoryId).Take(4).ToListAsync();
        ViewBag.Reviews = await db.ProductReviews.Where(r => r.ProductId == id && r.IsApproved).OrderByDescending(r => r.CreatedAt).ToListAsync();
        return View(p);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddReview(int productId, string customerName, int rating, string comment)
    {
        if (!string.IsNullOrWhiteSpace(customerName) && !string.IsNullOrWhiteSpace(comment))
        {
            db.ProductReviews.Add(new ProductReview { ProductId = productId, CustomerName = customerName.Trim(), Rating = Math.Clamp(rating, 1, 5), Comment = comment.Trim(), IsApproved = true, CreatedAt = DateTime.Now });
            await db.SaveChangesAsync();
            TempData["ReviewSuccess"] = "Cảm ơn bạn đã gửi đánh giá sản phẩm!";
        }
        return RedirectToAction(nameof(Details), new { id = productId });
    }

    [HttpGet]
    public async Task<IActionResult> QuickView(int id)
    {
        var p = await db.Products.Include(x => x.Origin).Include(x => x.Variants).FirstOrDefaultAsync(x => x.Id == id && x.IsActive);
        if (p == null) return NotFound();
        return Json(new
        {
            id = p.Id, name = p.Name, imageUrl = p.ImageUrl, originName = p.Origin?.Name ?? "Nhập khẩu",
            detailsUrl = Url.Action("Details", "Product", new { id = p.Id }),
            variants = p.Variants.OrderBy(v => v.EffectivePrice).Select(v => new
            {
                id = v.Id, sku = string.IsNullOrWhiteSpace(v.SKU) ? $"KF{p.Id:D4}{v.Id}" : v.SKU, weightOrSize = v.WeightOrSize,
                originalPrice = $"{v.OriginalPrice:N0}₫", effectivePrice = $"{v.EffectivePrice:N0}₫",
                discountPercent = v.DiscountPercent, stockQuantity = v.StockQuantity
            })
        });
    }
}
