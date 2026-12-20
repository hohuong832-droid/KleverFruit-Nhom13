using System.ComponentModel.DataAnnotations;

namespace KleverFruitMVC.Models.ViewModels;

public class CheckoutViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập họ tên người nhận")]
    [Display(Name = "Họ và tên")]
    public string CustomerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
    [Display(Name = "Số điện thoại")]
    public string Phone { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Email không hợp lệ")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập địa chỉ giao hàng")]
    [Display(Name = "Địa chỉ nhận hàng")]
    public string ShippingAddress { get; set; } = string.Empty;

    public string DeliveryMethod { get; set; } = "Delivery";
    public int? StoreId { get; set; }
    public string PaymentMethod { get; set; } = "COD";
    public string? Note { get; set; }
    public string? VoucherCode { get; set; }

    public List<CartItemViewModel> CartItems { get; set; } = new();
    public List<Store> Stores { get; set; } = new();
    public List<Voucher> ActiveVouchers { get; set; } = new();
    public decimal TotalAmount => CartItems.Sum(x => x.LineTotal);
}
