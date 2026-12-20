using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace KleverFruitMVC.Models.ViewModels;

public class TopProductStat
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int TotalSold { get; set; }
    public decimal TotalRevenue { get; set; }
}

public class AdminDashboardViewModel
{
    public int TotalProducts { get; set; }
    public int LowStockCount { get; set; }
    public int TotalOrders { get; set; }
    public int PendingOrders { get; set; }
    public int CompletedOrders { get; set; }
    public int TotalCustomers { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal PaidRevenue { get; set; }
    public int TotalStores { get; set; }
    public int TotalPosts { get; set; }
    public int UnresolvedChats { get; set; }
    public int TotalReviews { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }

    public List<Order> RecentOrders { get; set; } = new();
    public List<ProductVariant> LowStockVariants { get; set; } = new();
    public List<TopProductStat> TopProducts { get; set; } = new();

    public List<string> ChartLabels { get; set; } = new();
    public List<decimal> ChartValues { get; set; } = new();

    public List<string> StatusLabels { get; set; } = new();
    public List<int> StatusCounts { get; set; } = new();
}

public class ProductCreateEditViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm")]
    [Display(Name = "Tên sản phẩm")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Mô tả ngắn")]
    public string? ShortDescription { get; set; }

    [Display(Name = "Mô tả chi tiết")]
    public string? Description { get; set; }

    [Display(Name = "Đường dẫn ảnh")]
    public string ImageUrl { get; set; } = "/images/fruit-cherry.svg";

    [Display(Name = "Tải ảnh mới từ máy")]
    public IFormFile? ImageFile { get; set; }
    public string? HoverImageUrl { get; set; }
    public IFormFile? HoverImageFile { get; set; }

    [Display(Name = "Danh mục")]
    public int CategoryId { get; set; }

    [Display(Name = "Xuất xứ")]
    public int OriginId { get; set; }

    public bool IsBestSeller { get; set; }
    public bool IsGift { get; set; }
    public bool IsActive { get; set; } = true;

    // Quy cách mặc định (khi tạo mới)
    [Required(ErrorMessage = "Vui lòng nhập quy cách")]
    public string Variant1Name { get; set; } = "Hộp 500g";
    public decimal Variant1OriginalPrice { get; set; } = 500000;
    public decimal? Variant1SalePrice { get; set; }
    public int Variant1Stock { get; set; } = 30;
    public string? Variant1Sku { get; set; }

    public string? Variant2Name { get; set; }
    public decimal? Variant2OriginalPrice { get; set; }
    public decimal? Variant2SalePrice { get; set; }
    public int? Variant2Stock { get; set; }

    // Danh sách biến thể hiện có (khi chỉnh sửa)
    public List<ProductVariant> ExistingVariants { get; set; } = new();
}

public class AdminUserRowViewModel
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Role { get; set; } = "Customer";
    public bool IsLocked { get; set; }
    public int OrderCount { get; set; }
    public decimal TotalSpent { get; set; }
    public DateTime CreatedAt { get; set; }
}
