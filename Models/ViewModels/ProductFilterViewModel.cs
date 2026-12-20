namespace KleverFruitMVC.Models.ViewModels;

public class ProductFilterViewModel
{
    public string? Keyword { get; set; }
    public int? CategoryId { get; set; }
    public int? OriginId { get; set; }
    public string? PriceRange { get; set; }
    public string? SortBy { get; set; }
    public string? Type { get; set; }

    public List<Product> Products { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
    public List<Origin> Origins { get; set; } = new();
    public string CurrentTitle { get; set; } = "Tất cả sản phẩm";
}
