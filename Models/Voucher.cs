using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KleverFruitMVC.Models;

public class Voucher
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập mã giảm giá")]
    [StringLength(40)]
    [Display(Name = "Mã Voucher")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập tiêu đề ưu đãi")]
    [StringLength(150)]
    [Display(Name = "Tiêu đề ưu đãi")]
    public string Title { get; set; } = string.Empty;

    [StringLength(300)]
    [Display(Name = "Mô tả ngắn")]
    public string? Description { get; set; }

    /// <summary>
    /// Fixed (Giảm tiền cố định) | Percent (Giảm theo %)
    /// </summary>
    [Required, StringLength(20)]
    [Display(Name = "Loại giảm giá")]
    public string DiscountType { get; set; } = "Fixed";

    [Column(TypeName = "decimal(18,0)")]
    [Display(Name = "Giá trị giảm (VNĐ hoặc %)")]
    public decimal DiscountValue { get; set; }

    [Column(TypeName = "decimal(18,0)")]
    [Display(Name = "Đơn tối thiểu (VNĐ)")]
    public decimal MinOrderAmount { get; set; }

    [Column(TypeName = "decimal(18,0)")]
    [Display(Name = "Giảm tối đa (VNĐ, nếu theo %)")]
    public decimal? MaxDiscountAmount { get; set; }

    [Display(Name = "Giới hạn lượt dùng")]
    public int UsageLimit { get; set; } = 100;

    [Display(Name = "Đã sử dụng")]
    public int UsedCount { get; set; }

    [Display(Name = "Ngày hết hạn")]
    public DateTime ExpiryDate { get; set; } = DateTime.Now.AddMonths(3);

    [Display(Name = "Đang kích hoạt")]
    public bool IsActive { get; set; } = true;

    public decimal CalculateDiscount(decimal subtotal)
    {
        if (subtotal < MinOrderAmount) return 0;
        if (DiscountType == "Percent")
        {
            var raw = Math.Round(subtotal * DiscountValue / 100m);
            if (MaxDiscountAmount.HasValue && MaxDiscountAmount.Value > 0)
                raw = Math.Min(raw, MaxDiscountAmount.Value);
            return Math.Min(raw, subtotal);
        }
        return Math.Min(DiscountValue, subtotal);
    }
}
