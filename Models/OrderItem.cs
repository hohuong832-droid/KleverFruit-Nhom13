using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KleverFruitMVC.Models;

public class OrderItem
{
    public int Id { get; set; }

    public int OrderId { get; set; }
    public Order? Order { get; set; }

    public int ProductId { get; set; }
    public int ProductVariantId { get; set; }

    [Required, StringLength(200)]
    public string ProductName { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string VariantName { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,0)")]
    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }
}
