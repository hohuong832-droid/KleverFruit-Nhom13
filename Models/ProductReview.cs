using System.ComponentModel.DataAnnotations;

namespace KleverFruitMVC.Models;

public class ProductReview
{
    public int Id { get; set; }

    public int ProductId { get; set; }
    public Product? Product { get; set; }

    [Required, StringLength(120)]
    public string CustomerName { get; set; } = string.Empty;

    [Range(1, 5)]
    public int Rating { get; set; } = 5;

    [Required, StringLength(800)]
    public string Comment { get; set; } = string.Empty;

    [StringLength(800)]
    public string? AdminReply { get; set; }

    public bool IsApproved { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
