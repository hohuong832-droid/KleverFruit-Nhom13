using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KleverFruitMVC.Models;

public class Order
{
    public int Id { get; set; }

    [Required, StringLength(30)]
    public string OrderCode { get; set; } = string.Empty;

    public string? UserId { get; set; }
    public ApplicationUser? User { get; set; }

    [Required, StringLength(120)]
    [Display(Name = "Họ và tên")]
    public string CustomerName { get; set; } = string.Empty;

    [Required, StringLength(20)]
    [Display(Name = "Số điện thoại")]
    public string Phone { get; set; } = string.Empty;

    [StringLength(120)]
    [Display(Name = "Email")]
    public string? Email { get; set; }

    [Required, StringLength(300)]
    [Display(Name = "Địa chỉ giao hàng")]
    public string ShippingAddress { get; set; } = string.Empty;

    /// <summary>
    /// Delivery | Pickup
    /// </summary>
    [Required, StringLength(20)]
    public string DeliveryMethod { get; set; } = "Delivery";

    public int? StoreId { get; set; }
    public Store? Store { get; set; }

    /// <summary>
    /// COD | VNPay | BankTransfer
    /// </summary>
    [Required, StringLength(30)]
    public string PaymentMethod { get; set; } = "COD";

    /// <summary>
    /// Unpaid | Paid | Failed
    /// </summary>
    [Required, StringLength(20)]
    public string PaymentStatus { get; set; } = "Unpaid";

    [StringLength(60)]
    public string? VnPayTransactionNo { get; set; }

    public DateTime? PaidAt { get; set; }

    /// <summary>
    /// Pending | Confirmed | Shipping | Completed | Cancelled
    /// </summary>
    [Required, StringLength(30)]
    public string Status { get; set; } = "Pending";

    [StringLength(500)]
    [Display(Name = "Ghi chú / Lời chúc in thiệp")]
    public string? Note { get; set; }

    [StringLength(40)]
    public string? VoucherCode { get; set; }

    [Column(TypeName = "decimal(18,0)")]
    public decimal DiscountAmount { get; set; }

    [Column(TypeName = "decimal(18,0)")]
    public decimal TotalAmount { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
