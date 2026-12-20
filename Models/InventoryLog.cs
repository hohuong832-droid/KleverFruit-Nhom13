using System.ComponentModel.DataAnnotations;

namespace KleverFruitMVC.Models;

public class InventoryLog
{
    public int Id { get; set; }

    public int ProductVariantId { get; set; }
    public ProductVariant? ProductVariant { get; set; }

    [Required, StringLength(200)]
    public string ProductName { get; set; } = string.Empty;

    [Required, StringLength(120)]
    public string VariantName { get; set; } = string.Empty;

    /// <summary>
    /// Dương (+): Nhập kho / Hoàn kho | Âm (-): Xuất bán
    /// </summary>
    public int ChangeQuantity { get; set; }

    public int StockAfter { get; set; }

    [Required, StringLength(250)]
    public string Reason { get; set; } = string.Empty;

    [StringLength(120)]
    public string CreatedBy { get; set; } = "Hệ thống";

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
