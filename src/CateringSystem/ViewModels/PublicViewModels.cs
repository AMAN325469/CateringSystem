using System.ComponentModel.DataAnnotations;
using CateringSystem.Infrastructure;
using CateringSystem.Models;

namespace CateringSystem.ViewModels;

public class HomeViewModel
{
    public IReadOnlyList<Service> FeaturedServices { get; init; } = Array.Empty<Service>();
    public IReadOnlyList<Package> PopularPackages { get; init; } = Array.Empty<Package>();
    public IReadOnlyList<MenuItem> HighlightedDishes { get; init; } = Array.Empty<MenuItem>();
}

public class MenuViewModel
{
    public IReadOnlyList<Category> Categories { get; init; } = Array.Empty<Category>();
    public int? SelectedCategoryId { get; init; }
    public IReadOnlyList<MenuItem> Items { get; init; } = Array.Empty<MenuItem>();
}

public class BookingCreateViewModel
{
    public static readonly string[] AllowedEventTypes =
    [
        "Wedding",
        "Engagement",
        "Birthday",
        "Anniversary",
        "Corporate event",
        "Other"
    ];

    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Full name must be between 2 and 100 characters.")]
    [Display(Name = "Full Name")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email address is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [MaxLength(150, ErrorMessage = "Email cannot exceed 150 characters.")]
    [Display(Name = "Email Address")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone number is required.")]
    [RegularExpression(@"^\d{10}$", ErrorMessage = "Phone number must be exactly 10 digits.")]
    [Display(Name = "10-Digit Mobile Number")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please select an event type.")]
    [MaxLength(50)]
    [Display(Name = "Event Type")]
    public string EventType { get; set; } = string.Empty;

    [Required(ErrorMessage = "Event date is required.")]
    [FutureOrTodayDate(ErrorMessage = "Event date must be today or a future date.")]
    [DataType(DataType.Date)]
    [Display(Name = "Event Date")]
    public DateOnly? EventDate { get; set; }

    [Required(ErrorMessage = "Number of guests is required.")]
    [Range(10, 5000, ErrorMessage = "Number of guests must be between 10 and 5000.")]
    [Display(Name = "Number of Guests")]
    public int? Guests { get; set; }

    [Required(ErrorMessage = "Please select a catering package.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid catering package.")]
    [Display(Name = "Catering Package")]
    public int? PackageId { get; set; }

    [Required(ErrorMessage = "Event venue address is required.")]
    [StringLength(300, MinimumLength = 5, ErrorMessage = "Event address must be between 5 and 300 characters.")]
    [Display(Name = "Event Venue Address")]
    public string Address { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Additional requirements cannot exceed 1000 characters.")]
    [Display(Name = "Additional Requirements (Optional)")]
    public string? AdditionalRequirements { get; set; }

    /// <summary>
    /// Honeypot field for bot detection; must remain empty.
    /// </summary>
    public string? Website { get; set; }

    public IReadOnlyList<Package> AvailablePackages { get; set; } = Array.Empty<Package>();
}

public class BookingConfirmationViewModel
{
    public string BookingReference { get; init; } = string.Empty;
    public BookingStatus Status { get; init; }
    public string EventType { get; init; } = string.Empty;
    public DateOnly EventDate { get; init; }
    public int Guests { get; init; }
    public string PackageName { get; init; } = string.Empty;
    public decimal PricePerPlate { get; init; }
    public decimal EstimatedAmount => Guests * PricePerPlate;
    public DateTime CreatedAt { get; init; }
}

public class BookingTrackViewModel
{
    [Required(ErrorMessage = "Booking reference is required.")]
    [MaxLength(30)]
    [Display(Name = "Booking Reference")]
    public string BookingReference { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email address is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [MaxLength(150)]
    [Display(Name = "Email Address Used During Booking")]
    public string Email { get; set; } = string.Empty;

    public BookingConfirmationViewModel? Result { get; set; }
    public bool Searched { get; set; }
}

public class ContactViewModel
{
    [Required(ErrorMessage = "Your name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters.")]
    [Display(Name = "Your Name")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email address is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [MaxLength(150)]
    [Display(Name = "Email Address")]
    public string Email { get; set; } = string.Empty;

    [RegularExpression(@"^$|^\d{10}$", ErrorMessage = "Phone number must be exactly 10 digits if provided.")]
    [Display(Name = "Phone Number (Optional)")]
    public string? Phone { get; set; }

    [Required(ErrorMessage = "Message is required.")]
    [StringLength(2000, MinimumLength = 10, ErrorMessage = "Message must be between 10 and 2000 characters.")]
    [Display(Name = "Message")]
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Honeypot field for bot detection; must remain empty.
    /// </summary>
    public string? Website { get; set; }
}
