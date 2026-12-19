using System.ComponentModel.DataAnnotations;

namespace CateringSystem.Models;

/// <summary>
/// Menu category grouping related dishes.
/// </summary>
public class Category
{
    public int CategoryId { get; set; }

    [Required]
    [MaxLength(60)]
    public string CategoryName { get; set; } = string.Empty;

    public ICollection<MenuItem> MenuItems { get; set; } = new List<MenuItem>();
}
