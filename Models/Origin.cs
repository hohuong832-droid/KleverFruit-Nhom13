using System.ComponentModel.DataAnnotations;

namespace KleverFruitMVC.Models;

public class Origin
{
    public int Id { get; set; }

    [Required, StringLength(80)]
    [Display(Name = "Xuất xứ")]
    public string Name { get; set; } = string.Empty;

    [StringLength(10)]
    public string Code { get; set; } = string.Empty;

    public ICollection<Product> Products { get; set; } = new List<Product>();
}
