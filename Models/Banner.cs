using System.ComponentModel.DataAnnotations;

namespace KleverFruitMVC.Models;

public class Banner
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tiêu đề banner")]
    [StringLength(180)]
    [Display(Name = "Tiêu đề Banner")]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(400)]
    [Display(Name = "Đường dẫn ảnh")]
    public string ImageUrl { get; set; } = string.Empty;

    [StringLength(300)]
    [Display(Name = "Đường dẫn khi bấm vào")]
    public string LinkUrl { get; set; } = "/Product";

    [Display(Name = "Thứ tự hiển thị")]
    public int DisplayOrder { get; set; } = 1;

    [Display(Name = "Đang hiển thị")]
    public bool IsActive { get; set; } = true;
}
