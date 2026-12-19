using CateringSystem.Models;
using CateringSystem.ViewModels;

namespace CateringSystem.Services;

/// <summary>
/// Manages booking creation, tracking, admin search/filtering, status transitions, and CSV export.
/// </summary>
public interface IBookingService
{
    Task<(bool Succeeded, BookingConfirmationViewModel? Confirmation, string? ErrorMessage)> CreateBookingAsync(
        BookingCreateViewModel model,
        CancellationToken cancellationToken = default);

    Task<BookingConfirmationViewModel?> GetConfirmationAsync(
        string bookingReference,
        CancellationToken cancellationToken = default);

    Task<BookingConfirmationViewModel?> TrackBookingAsync(
        string bookingReference,
        string email,
        CancellationToken cancellationToken = default);

    Task<PagedResult<Booking>> GetBookingsAsync(
        BookingFilterViewModel filter,
        int pageSize = 10,
        CancellationToken cancellationToken = default);

    Task<BookingDetailsViewModel?> GetBookingDetailsAsync(
        int bookingId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult> UpdateStatusAsync(
        int bookingId,
        BookingStatus newStatus,
        byte[] rowVersion,
        CancellationToken cancellationToken = default);

    Task<AdminDashboardViewModel> GetDashboardStatsAsync(CancellationToken cancellationToken = default);

    Task<byte[]> ExportBookingsCsvAsync(
        BookingFilterViewModel filter,
        CancellationToken cancellationToken = default);
}
