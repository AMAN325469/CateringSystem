using System.ComponentModel.DataAnnotations;

namespace CateringSystem.Models;

/// <summary>
/// Individual dish offered on the catering menu.
/// </summary>
public class MenuItem
{
    public int MenuItemId { get; set; }

    public int CategoryId { get; set; }

    [Required]
    [MaxLength(100)]
    public string ItemName { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    public decimal Price { get; set; }

    [MaxLength(260)]
    public string? ImagePath { get; set; }

    public bool IsAvailable { get; set; } = true;

    public Category? Category { get; set; }
}
