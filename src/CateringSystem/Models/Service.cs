using System.ComponentModel.DataAnnotations;

namespace CateringSystem.Models;

/// <summary>
/// Catering service offering (e.g., Wedding catering, Corporate events).
/// </summary>
public class Service
{
    public int ServiceId { get; set; }

    [Required]
    [MaxLength(80)]
    public string ServiceName { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    [MaxLength(260)]
    public string? ImagePath { get; set; }

    public bool IsActive { get; set; } = true;
}
