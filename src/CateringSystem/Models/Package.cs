using System.ComponentModel.DataAnnotations;

namespace CateringSystem.Models;

/// <summary>
/// Catering package priced per plate with guest capacity range.
/// </summary>
public class Package
{
    public int PackageId { get; set; }

    [Required]
    [MaxLength(60)]
    public string PackageName { get; set; } = string.Empty;

    [Required]
    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int MinGuests { get; set; }

    public int MaxGuests { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
