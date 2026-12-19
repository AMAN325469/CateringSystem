using System.ComponentModel.DataAnnotations;

namespace CateringSystem.Models;

/// <summary>
/// Event catering booking submitted by a customer.
/// </summary>
public class Booking
{
    public int BookingId { get; set; }

    [Required]
    [MaxLength(30)]
    public string BookingReference { get; set; } = string.Empty;

    public int CustomerId { get; set; }

    public int PackageId { get; set; }

    [Required]
    [MaxLength(50)]
    public string EventType { get; set; } = string.Empty;

    public DateOnly EventDate { get; set; }

    public int Guests { get; set; }

    [Required]
    [MaxLength(300)]
    public string Address { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? AdditionalRequirements { get; set; }

    public BookingStatus Status { get; set; } = BookingStatus.Pending;

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    public Customer? Customer { get; set; }

    public Package? Package { get; set; }
}
