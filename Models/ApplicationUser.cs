using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace KleverFruitMVC.Models;

public class ApplicationUser : IdentityUser
{
    [Required, StringLength(120)]
    public string FullName { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Address { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
