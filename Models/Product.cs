using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KleverFruitMVC.Models;

public class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm")]
    [StringLength(200)]
    [Display(Name = "Tên sản phẩm")]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(220)]
    public string Slug { get; set; } = string.Empty;

    [StringLength(400)]
    [Display(Name = "Mô tả ngắn")]
    public string? ShortDescription { get; set; }

    [Display(Name = "Mô tả chi tiết")]
    public string? Description { get; set; }

    [StringLength(300)]
    [Display(Name = "Đường dẫn ảnh")]
    public string ImageUrl { get; set; } = "/images/fruit-cherry.svg";

    [StringLength(300)]
    [Display(Name = "Ảnh phụ khi di chuột")]
    public string? HoverImageUrl { get; set; }

    [Display(Name = "Danh mục")]
    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    [Display(Name = "Xuất xứ")]
    public int OriginId { get; set; }
    public Origin? Origin { get; set; }

    [Display(Name = "Best Seller")]
    public bool IsBestSeller { get; set; }

    [Display(Name = "Quà tặng")]
    public bool IsGift { get; set; }

    [Display(Name = "Đang kinh doanh")]
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public ICollection<ProductVariant> Variants { get; set; } = new List<ProductVariant>();

    [NotMapped]
    public decimal MinPrice => Variants.Any() ? Variants.Min(v => v.EffectivePrice) : 0;

    [NotMapped]
    public decimal MaxPrice => Variants.Any() ? Variants.Max(v => v.EffectivePrice) : 0;

    [NotMapped]
    public int MaxDiscountPercent => Variants.Any() ? Variants.Max(v => v.DiscountPercent) : 0;
}
