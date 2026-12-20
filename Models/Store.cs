using System.ComponentModel.DataAnnotations;

namespace KleverFruitMVC.Models;

public class Store
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    [Display(Name = "Tên cửa hàng")]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(80)]
    [Display(Name = "Tỉnh / Thành phố")]
    public string City { get; set; } = "Hà Nội";

    [Required, StringLength(80)]
    [Display(Name = "Quận / Huyện")]
    public string District { get; set; } = string.Empty;

    [Required, StringLength(250)]
    [Display(Name = "Địa chỉ")]
    public string Address { get; set; } = string.Empty;

    [StringLength(30)]
    [Display(Name = "Số điện thoại")]
    public string Phone { get; set; } = "1900 63 38 83";

    [Display(Name = "Đang hoạt động")]
    public bool IsActive { get; set; } = true;
}
