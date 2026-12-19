using CateringSystem.Models;

namespace CateringSystem.Services;

/// <summary>
/// Pure domain rules governing allowed booking status transitions.
/// </summary>
public static class BookingStatusRules
{
    private static readonly IReadOnlyDictionary<BookingStatus, BookingStatus[]> AllowedTransitions =
        new Dictionary<BookingStatus, BookingStatus[]>
        {
            [BookingStatus.Pending] = [BookingStatus.Confirmed, BookingStatus.Rejected],
            [BookingStatus.Confirmed] = [BookingStatus.Completed, BookingStatus.Rejected],
            [BookingStatus.Rejected] = [],
            [BookingStatus.Completed] = []
        };

    public static bool CanTransition(BookingStatus from, BookingStatus to) =>
        AllowedTransitions.TryGetValue(from, out var allowed) && allowed.Contains(to);

    public static IReadOnlyList<BookingStatus> GetAllowedNextStatuses(BookingStatus current) =>
        AllowedTransitions.TryGetValue(current, out var allowed) ? allowed : [];
}
