namespace KleverFruitMVC.Models.ViewModels;

public class HomeViewModel
{
    public List<Product> BestSellers { get; set; } = new();
    public List<Product> GiftProducts { get; set; } = new();
    public List<Product> SeasonalProducts { get; set; } = new();
    public List<Product> DailyProducts { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
    public List<Origin> Origins { get; set; } = new();
    public List<Post> FeaturedPosts { get; set; } = new();
    public List<Post> StoryPosts { get; set; } = new();
    public List<Store> Stores { get; set; } = new();
    public List<Banner> Banners { get; set; } = new();
}
