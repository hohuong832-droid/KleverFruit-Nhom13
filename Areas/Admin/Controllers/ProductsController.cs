using KleverFruitMVC.Data;
using KleverFruitMVC.Models;
using KleverFruitMVC.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KleverFruitMVC.Areas.Admin.Controllers;

[Area("Admin"), Authorize(Roles = "Admin")]
public class ProductsController(AppDbContext db, IWebHostEnvironment env) : Controller
{
    private async Task LoadDropdownsAsync()
    {
        ViewBag.Categories = await db.Categories.OrderBy(c => c.DisplayOrder).ToListAsync();
        ViewBag.Origins = await db.Origins.OrderBy(o => o.Name).ToListAsync();
    }

    private async Task<string?> SaveFileAsync(IFormFile? file)
    {
        if (file == null || file.Length == 0) return null;
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (ext is not (".jpg" or ".jpeg" or ".png" or ".webp" or ".gif")) return null;
        var dir = Path.Combine(env.WebRootPath, "uploads");
        Directory.CreateDirectory(dir);
        var name = $"{Guid.NewGuid():N}{ext}";
        await using var fs = new FileStream(Path.Combine(dir, name), FileMode.Create);
        await file.CopyToAsync(fs);
        return $"/uploads/{name}";
    }

    public async Task<IActionResult> Index(string? keyword, int? categoryId, int? originId, string? status)
    {
        var q = db.Products.Include(p => p.Category).Include(p => p.Origin).Include(p => p.Variants).AsQueryable();
        if (!string.IsNullOrWhiteSpace(keyword)) q = q.Where(p => p.Name.ToLower().Contains(keyword.Trim().ToLower()));
        if (categoryId.HasValue) q = q.Where(p => p.CategoryId == categoryId.Value);
        if (originId.HasValue) q = q.Where(p => p.OriginId == originId.Value);
        q = status switch
        {
            "active" => q.Where(p => p.IsActive), "hidden" => q.Where(p => !p.IsActive),
            "bestseller" => q.Where(p => p.IsBestSeller), "gift" => q.Where(p => p.IsGift), _ => q
        };
        await LoadDropdownsAsync();
        ViewBag.Keyword = keyword; ViewBag.CategoryId = categoryId; ViewBag.OriginId = originId; ViewBag.Status = status;
        return View(await q.OrderByDescending(p => p.Id).ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Create() { await LoadDropdownsAsync(); return View(new ProductCreateEditViewModel()); }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductCreateEditViewModel vm)
    {
        if (!ModelState.IsValid) { await LoadDropdownsAsync(); return View(vm); }
        var product = new Product
        {
            Name = vm.Name, Slug = vm.Name.ToLower().Replace(" ", "-") + "-" + DateTime.Now.Ticks % 10000,
            ShortDescription = vm.ShortDescription, Description = vm.Description,
            ImageUrl = await SaveFileAsync(vm.ImageFile) ?? (string.IsNullOrWhiteSpace(vm.ImageUrl) ? "/images/fruit-cherry.svg" : vm.ImageUrl),
            HoverImageUrl = await SaveFileAsync(vm.HoverImageFile) ?? (string.IsNullOrWhiteSpace(vm.HoverImageUrl) ? null : vm.HoverImageUrl.Trim()),
            CategoryId = vm.CategoryId, OriginId = vm.OriginId, IsBestSeller = vm.IsBestSeller, IsGift = vm.IsGift, IsActive = vm.IsActive,
            Variants =
            [
                new ProductVariant
                {
                    WeightOrSize = vm.Variant1Name, OriginalPrice = vm.Variant1OriginalPrice, SalePrice = vm.Variant1SalePrice,
                    StockQuantity = vm.Variant1Stock, SKU = string.IsNullOrWhiteSpace(vm.Variant1Sku) ? $"KF-{DateTime.Now:HHmmss}" : vm.Variant1Sku
                }
            ]
        };
        if (!string.IsNullOrWhiteSpace(vm.Variant2Name) && vm.Variant2OriginalPrice.HasValue)
            product.Variants.Add(new ProductVariant
            {
                WeightOrSize = vm.Variant2Name, OriginalPrice = vm.Variant2OriginalPrice.Value,
                SalePrice = vm.Variant2SalePrice, StockQuantity = vm.Variant2Stock ?? 20, SKU = $"KF-{DateTime.Now:HHmmss}-2"
            });

        db.Products.Add(product);
        await db.SaveChangesAsync();
        TempData["Success"] = "Đã thêm sản phẩm mới thành công!";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var p = await db.Products.Include(x => x.Variants).FirstOrDefaultAsync(x => x.Id == id);
        if (p == null) return NotFound();
        var vars = p.Variants.OrderBy(v => v.Id).ToList();
        var v0 = vars.FirstOrDefault();
        await LoadDropdownsAsync();
        return View(new ProductCreateEditViewModel
        {
            Id = p.Id, Name = p.Name, ShortDescription = p.ShortDescription, Description = p.Description,
            ImageUrl = p.ImageUrl, HoverImageUrl = p.HoverImageUrl, CategoryId = p.CategoryId, OriginId = p.OriginId,
            IsBestSeller = p.IsBestSeller, IsGift = p.IsGift, IsActive = p.IsActive,
            Variant1Name = v0?.WeightOrSize ?? "Tiêu chuẩn", Variant1OriginalPrice = v0?.OriginalPrice ?? 0,
            Variant1SalePrice = v0?.SalePrice, Variant1Stock = v0?.StockQuantity ?? 0, ExistingVariants = vars
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProductCreateEditViewModel vm)
    {
        var p = await db.Products.FindAsync(vm.Id);
        if (p == null) return NotFound();
        p.Name = vm.Name; p.ShortDescription = vm.ShortDescription; p.Description = vm.Description;
        p.ImageUrl = await SaveFileAsync(vm.ImageFile) ?? vm.ImageUrl;
        p.HoverImageUrl = await SaveFileAsync(vm.HoverImageFile) ?? (string.IsNullOrWhiteSpace(vm.HoverImageUrl) ? null : vm.HoverImageUrl.Trim());
        p.CategoryId = vm.CategoryId; p.OriginId = vm.OriginId;
        p.IsBestSeller = vm.IsBestSeller; p.IsGift = vm.IsGift; p.IsActive = vm.IsActive;
        await db.SaveChangesAsync();
        TempData["Success"] = "Đã cập nhật thông tin sản phẩm!";
        return RedirectToAction(nameof(Edit), new { id = p.Id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddVariant(int productId, string weightOrSize, decimal originalPrice, decimal? salePrice, int stockQuantity, string? sku)
    {
        if (string.IsNullOrWhiteSpace(weightOrSize) || originalPrice <= 0)
            TempData["Error"] = "Vui lòng nhập đầy đủ quy cách và giá gốc hợp lệ.";
        else
        {
            db.ProductVariants.Add(new ProductVariant
            {
                ProductId = productId, WeightOrSize = weightOrSize.Trim(), OriginalPrice = originalPrice, SalePrice = salePrice,
                StockQuantity = stockQuantity, SKU = string.IsNullOrWhiteSpace(sku) ? $"KF-{productId}-{DateTime.Now:HHmmss}" : sku.Trim()
            });
            await db.SaveChangesAsync();
            TempData["Success"] = $"Đã thêm quy cách '{weightOrSize}'!";
        }
        return RedirectToAction(nameof(Edit), new { id = productId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateVariant(int id, int productId, string weightOrSize, decimal originalPrice, decimal? salePrice, int stockQuantity)
    {
        var v = await db.ProductVariants.Include(x => x.Product).FirstOrDefaultAsync(x => x.Id == id);
        if (v != null)
        {
            var diff = stockQuantity - v.StockQuantity;
            v.WeightOrSize = weightOrSize; v.OriginalPrice = originalPrice; v.SalePrice = salePrice; v.StockQuantity = stockQuantity;
            if (diff != 0)
                db.InventoryLogs.Add(new InventoryLog
                {
                    ProductVariantId = v.Id, ProductName = v.Product?.Name ?? "", VariantName = v.WeightOrSize,
                    ChangeQuantity = diff, StockAfter = v.StockQuantity,
                    Reason = diff > 0 ? "Admin nhập thêm kho" : "Admin điều chỉnh kho",
                    CreatedBy = User.Identity?.Name ?? "Admin", CreatedAt = DateTime.Now
                });
            await db.SaveChangesAsync();
            TempData["Success"] = "Đã cập nhật quy cách & tồn kho!";
        }
        return RedirectToAction(nameof(Edit), new { id = productId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteVariant(int id, int productId)
    {
        if (await db.ProductVariants.CountAsync(v => v.ProductId == productId) <= 1)
            TempData["Error"] = "Sản phẩm phải có ít nhất 1 quy cách bán.";
        else if (await db.ProductVariants.FindAsync(id) is { } v)
        {
            db.ProductVariants.Remove(v); await db.SaveChangesAsync();
            TempData["Success"] = "Đã xóa quy cách sản phẩm.";
        }
        return RedirectToAction(nameof(Edit), new { id = productId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        if (await db.Products.FindAsync(id) is { } p) { p.IsActive = !p.IsActive; await db.SaveChangesAsync(); TempData["Success"] = p.IsActive ? "Đã mở bán sản phẩm." : "Đã ẩn sản phẩm khỏi cửa hàng."; }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        if (await db.Products.FindAsync(id) is { } p) { db.Products.Remove(p); await db.SaveChangesAsync(); TempData["Success"] = "Đã xóa sản phẩm."; }
        return RedirectToAction(nameof(Index));
    }
}
