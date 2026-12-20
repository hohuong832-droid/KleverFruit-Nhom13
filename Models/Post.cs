using System.ComponentModel.DataAnnotations;

namespace KleverFruitMVC.Models;

public class Post
{
    public int Id { get; set; }

    [Required, StringLength(220)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(240)]
    public string Slug { get; set; } = string.Empty;

    [StringLength(400)]
    public string Summary { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    [StringLength(300)]
    public string ImageUrl { get; set; } = "/images/banner-gift.svg";

    public DateTime PublishedAt { get; set; } = DateTime.Now;

    public bool IsFeatured { get; set; } = true;
}
