using System.ComponentModel.DataAnnotations;

namespace KleverFruitMVC.Models;

public class Category
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên danh mục")]
    [StringLength(120)]
    [Display(Name = "Tên danh mục")]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(140)]
    public string Slug { get; set; } = string.Empty;

    /// <summary>
    /// Product | Gift | Daily
    /// </summary>
    [Required, StringLength(30)]
    [Display(Name = "Nhóm hiển thị")]
    public string CategoryType { get; set; } = "Product";

    public int? ParentId { get; set; }
    public Category? Parent { get; set; }
    public ICollection<Category> Children { get; set; } = new List<Category>();

    [Display(Name = "Thứ tự hiển thị")]
    public int DisplayOrder { get; set; }

    public ICollection<Product> Products { get; set; } = new List<Product>();
}
