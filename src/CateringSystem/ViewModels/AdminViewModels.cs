using System.ComponentModel.DataAnnotations;
using CateringSystem.Models;

namespace CateringSystem.ViewModels;

public record ServiceResult(bool Succeeded, string? ErrorMessage = null)
{
    public static ServiceResult Ok() => new(true);
    public static ServiceResult Fail(string message) => new(false, message);
}

public class AdminDashboardViewModel
{
    public int TotalBookings { get; init; }
    public int PendingBookings { get; init; }
    public int ConfirmedBookings { get; init; }
    public int RejectedBookings { get; init; }
    public int CompletedBookings { get; init; }
    public int TotalCustomers { get; init; }
    public int UnreadMessages { get; init; }
    public IReadOnlyList<Booking> RecentBookings { get; init; } = Array.Empty<Booking>();
    public IReadOnlyList<Booking> UpcomingConfirmedEvents { get; init; } = Array.Empty<Booking>();
}

public class BookingFilterViewModel
{
    public string? Search { get; set; }
    public BookingStatus? Status { get; set; }
    public DateOnly? FromDate { get; set; }
    public DateOnly? ToDate { get; set; }
    public string SortBy { get; set; } = "created_desc";
    public int Page { get; set; } = 1;
}

public class BookingListViewModel
{
    public BookingFilterViewModel Filter { get; init; } = new();
    public PagedResult<Booking> Bookings { get; init; } = new();
}

public class BookingDetailsViewModel
{
    public Booking Booking { get; init; } = null!;
    public IReadOnlyList<BookingStatus> AllowedNextStatuses { get; init; } = Array.Empty<BookingStatus>();
    public decimal EstimatedAmount => Booking.Guests * (Booking.Package?.Price ?? 0m);
}

public class MenuItemFormViewModel
{
    public int MenuItemId { get; set; }

    [Required(ErrorMessage = "Please select a category.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a category.")]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Item name is required.")]
    [StringLength(100, MinimumLength = 2)]
    [Display(Name = "Dish Name")]
    public string ItemName { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "Description")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Price is required.")]
    [Range(typeof(decimal), "1", "100000", ErrorMessage = "Price must be greater than 0.")]
    [Display(Name = "Price (₹)")]
    public decimal Price { get; set; }

    [Display(Name = "Available on Menu")]
    public bool IsAvailable { get; set; } = true;

    public string? ExistingImagePath { get; set; }

    [Display(Name = "Dish Image (JPG, PNG, WEBP, max 2 MB)")]
    public IFormFile? ImageFile { get; set; }

    public IReadOnlyList<Category> Categories { get; set; } = Array.Empty<Category>();
}

public class CategoryFormViewModel
{
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Category name is required.")]
    [StringLength(60, MinimumLength = 2)]
    [Display(Name = "Category Name")]
    public string CategoryName { get; set; } = string.Empty;
}

public class PackageFormViewModel : IValidatableObject
{
    public int PackageId { get; set; }

    [Required(ErrorMessage = "Package name is required.")]
    [StringLength(60, MinimumLength = 2)]
    [Display(Name = "Package Name")]
    public string PackageName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Inclusions description is required.")]
    [StringLength(1000, MinimumLength = 5)]
    [Display(Name = "Inclusions (comma-separated)")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Price per plate is required.")]
    [Range(typeof(decimal), "1", "100000", ErrorMessage = "Price per plate must be greater than 0.")]
    [Display(Name = "Price Per Plate (₹)")]
    public decimal Price { get; set; }

    [Required]
    [Range(1, 5000, ErrorMessage = "Minimum guests must be at least 1.")]
    [Display(Name = "Minimum Guests")]
    public int MinGuests { get; set; } = 50;

    [Required]
    [Range(1, 5000, ErrorMessage = "Maximum guests must be between 1 and 5000.")]
    [Display(Name = "Maximum Guests")]
    public int MaxGuests { get; set; } = 200;

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (MaxGuests < MinGuests)
        {
            yield return new ValidationResult(
                "Maximum guests must be greater than or equal to minimum guests.",
                [nameof(MaxGuests)]);
        }
    }
}

public class ServiceFormViewModel
{
    public int ServiceId { get; set; }

    [Required(ErrorMessage = "Service name is required.")]
    [StringLength(80, MinimumLength = 2)]
    [Display(Name = "Service Name")]
    public string ServiceName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required.")]
    [StringLength(500, MinimumLength = 5)]
    [Display(Name = "Description")]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    public string? ExistingImagePath { get; set; }

    [Display(Name = "Service Image (JPG, PNG, WEBP, max 2 MB)")]
    public IFormFile? ImageFile { get; set; }
}

public class CustomerListItemViewModel
{
    public int CustomerId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Phone { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
    public int BookingCount { get; init; }
}

public class CustomerListViewModel
{
    public string? Search { get; init; }
    public PagedResult<CustomerListItemViewModel> Customers { get; init; } = new();
}

public class CustomerDetailsViewModel
{
    public Customer Customer { get; init; } = null!;
    public IReadOnlyList<Booking> Bookings { get; init; } = Array.Empty<Booking>();
}

public class ContactMessageListViewModel
{
    public bool? UnreadOnly { get; init; }
    public PagedResult<ContactMessage> Messages { get; init; } = new();
}
