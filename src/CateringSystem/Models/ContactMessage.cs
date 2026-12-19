using System.ComponentModel.DataAnnotations;

namespace CateringSystem.Models;

/// <summary>
/// Public contact inquiry message stored for admin review.
/// </summary>
public class ContactMessage
{
    public int MessageId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(10)]
    public string? Phone { get; set; }

    [Required]
    [MaxLength(2000)]
    public string Message { get; set; } = string.Empty;

    public bool IsRead { get; set; } = false;

    public DateTime CreatedAt { get; set; }
}
