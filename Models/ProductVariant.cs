using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KleverFruitMVC.Models;

public class ProductVariant
{
    public int Id { get; set; }

    public int ProductId { get; set; }
    public Product? Product { get; set; }

    [Required, StringLength(100)]
    [Display(Name = "Quy cách / Trọng lượng")]
    public string WeightOrSize { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,0)")]
    [Display(Name = "Giá gốc")]
    public decimal OriginalPrice { get; set; }

    [Column(TypeName = "decimal(18,0)")]
    [Display(Name = "Giá khuyến mãi")]
    public decimal? SalePrice { get; set; }

    [Display(Name = "Tồn kho")]
    public int StockQuantity { get; set; } = 50;

    [StringLength(50)]
    public string? SKU { get; set; }

    [NotMapped]
    public decimal EffectivePrice => (SalePrice.HasValue && SalePrice.Value > 0 && SalePrice.Value < OriginalPrice)
        ? SalePrice.Value
        : OriginalPrice;

    [NotMapped]
    public int DiscountPercent => (SalePrice.HasValue && SalePrice.Value > 0 && SalePrice.Value < OriginalPrice && OriginalPrice > 0)
        ? (int)Math.Round((OriginalPrice - SalePrice.Value) / OriginalPrice * 100)
        : 0;
}
