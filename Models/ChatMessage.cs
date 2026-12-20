using System.ComponentModel.DataAnnotations;

namespace KleverFruitMVC.Models;

public class ChatMessage
{
    public int Id { get; set; }

    [StringLength(120)]
    public string SenderName { get; set; } = "Khách vãng lai";

    [Required, StringLength(1000)]
    public string CustomerMessage { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? BotReply { get; set; }

    [StringLength(1500)]
    public string? AdminReply { get; set; }

    public bool IsResolved { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public DateTime? RepliedAt { get; set; }
}
