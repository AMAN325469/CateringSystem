using CateringSystem.Data;
using CateringSystem.Infrastructure;
using CateringSystem.Models;
using CateringSystem.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace CateringSystem.Services;

public class BookingService : IBookingService
{
    private readonly ApplicationDbContext _db;
    private readonly IBookingReferenceGenerator _referenceGenerator;

    public BookingService(ApplicationDbContext db, IBookingReferenceGenerator referenceGenerator)
    {
        _db = db;
        _referenceGenerator = referenceGenerator;
    }

    public async Task<(bool Succeeded, BookingConfirmationViewModel? Confirmation, string? ErrorMessage)> CreateBookingAsync(
        BookingCreateViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (model.PackageId is null || model.EventDate is null || model.Guests is null)
        {
            return (false, null, "Required booking details are missing.");
        }

        var package = await _db.Packages
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.PackageId == model.PackageId.Value && p.IsActive, cancellationToken);

        if (package is null)
        {
            return (false, null, "The selected catering package is not available.");
        }

        var normalizedEmail = model.Email.Trim().ToLowerInvariant();
        var useTransaction = _db.Database.IsRelational();
        await using var transaction = useTransaction
            ? await _db.Database.BeginTransactionAsync(cancellationToken)
            : null;

        var customer = await _db.Customers
            .FirstOrDefaultAsync(c => c.Email == normalizedEmail, cancellationToken);

        if (customer is null)
        {
            customer = new Customer
            {
                Name = model.Name.Trim(),
                Email = normalizedEmail,
                Phone = model.Phone.Trim(),
                Address = model.Address.Trim()
            };
            _db.Customers.Add(customer);
            await _db.SaveChangesAsync(cancellationToken);
        }
        else
        {
            customer.Name = model.Name.Trim();
            customer.Phone = model.Phone.Trim();
            if (string.IsNullOrWhiteSpace(customer.Address))
            {
                customer.Address = model.Address.Trim();
            }
            await _db.SaveChangesAsync(cancellationToken);
        }

        string reference = string.Empty;
        for (var attempt = 0; attempt < 10; attempt++)
        {
            var candidate = _referenceGenerator.Generate();
            var exists = await _db.Bookings.AnyAsync(b => b.BookingReference == candidate, cancellationToken);
            if (!exists)
            {
                reference = candidate;
                break;
            }
        }

        if (string.IsNullOrEmpty(reference))
        {
            return (false, null, "Unable to generate a unique booking reference. Please try again.");
        }

        var booking = new Booking
        {
            BookingReference = reference,
            CustomerId = customer.CustomerId,
            PackageId = package.PackageId,
            EventType = model.EventType.Trim(),
            EventDate = model.EventDate.Value,
            Guests = model.Guests.Value,
            Address = model.Address.Trim(),
            AdditionalRequirements = string.IsNullOrWhiteSpace(model.AdditionalRequirements)
                ? null
                : model.AdditionalRequirements.Trim(),
            Status = BookingStatus.Pending
        };

        _db.Bookings.Add(booking);
        await _db.SaveChangesAsync(cancellationToken);

        if (transaction is not null)
        {
            await transaction.CommitAsync(cancellationToken);
        }

        var confirmation = new BookingConfirmationViewModel
        {
            BookingReference = booking.BookingReference,
            Status = booking.Status,
            EventType = booking.EventType,
            EventDate = booking.EventDate,
            Guests = booking.Guests,
            PackageName = package.PackageName,
            PricePerPlate = package.Price,
            CreatedAt = booking.CreatedAt
        };

        return (true, confirmation, null);
    }

    public async Task<BookingConfirmationViewModel?> GetConfirmationAsync(
        string bookingReference,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(bookingReference))
        {
            return null;
        }

        var normalized = bookingReference.Trim().ToUpperInvariant();
        return await _db.Bookings
            .AsNoTracking()
            .Include(b => b.Package)
            .Where(b => b.BookingReference == normalized)
            .Select(b => new BookingConfirmationViewModel
            {
                BookingReference = b.BookingReference,
                Status = b.Status,
                EventType = b.EventType,
                EventDate = b.EventDate,
                Guests = b.Guests,
                PackageName = b.Package != null ? b.Package.PackageName : string.Empty,
                PricePerPlate = b.Package != null ? b.Package.Price : 0m,
                CreatedAt = b.CreatedAt
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<BookingConfirmationViewModel?> TrackBookingAsync(
        string bookingReference,
        string email,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(bookingReference) || string.IsNullOrWhiteSpace(email))
        {
            return null;
        }

        var normalizedRef = bookingReference.Trim().ToUpperInvariant();
        var normalizedEmail = email.Trim().ToLowerInvariant();

        return await _db.Bookings
            .AsNoTracking()
            .Include(b => b.Package)
            .Include(b => b.Customer)
            .Where(b => b.BookingReference == normalizedRef &&
                        b.Customer != null &&
                        b.Customer.Email == normalizedEmail)
            .Select(b => new BookingConfirmationViewModel
            {
                BookingReference = b.BookingReference,
                Status = b.Status,
                EventType = b.EventType,
                EventDate = b.EventDate,
                Guests = b.Guests,
                PackageName = b.Package != null ? b.Package.PackageName : string.Empty,
                PricePerPlate = b.Package != null ? b.Package.Price : 0m,
                CreatedAt = b.CreatedAt
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<PagedResult<Booking>> GetBookingsAsync(
        BookingFilterViewModel filter,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var query = BuildFilteredQuery(filter);
        var page = Math.Max(1, filter.Page);
        var total = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Booking>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = total
        };
    }

    public async Task<BookingDetailsViewModel?> GetBookingDetailsAsync(
        int bookingId,
        CancellationToken cancellationToken = default)
    {
        var booking = await _db.Bookings
            .AsNoTracking()
            .Include(b => b.Customer)
            .Include(b => b.Package)
            .FirstOrDefaultAsync(b => b.BookingId == bookingId, cancellationToken);

        if (booking is null)
        {
            return null;
        }

        return new BookingDetailsViewModel
        {
            Booking = booking,
            AllowedNextStatuses = BookingStatusRules.GetAllowedNextStatuses(booking.Status)
        };
    }

    public async Task<ServiceResult> UpdateStatusAsync(
        int bookingId,
        BookingStatus newStatus,
        byte[] rowVersion,
        CancellationToken cancellationToken = default)
    {
        var booking = await _db.Bookings.FirstOrDefaultAsync(b => b.BookingId == bookingId, cancellationToken);
        if (booking is null)
        {
            return ServiceResult.Fail("Booking not found.");
        }

        if (!BookingStatusRules.CanTransition(booking.Status, newStatus))
        {
            return ServiceResult.Fail(
                $"Cannot change status from {booking.Status} to {newStatus}.");
        }

        _db.Entry(booking).Property(b => b.RowVersion).OriginalValue = rowVersion;
        booking.Status = newStatus;
        booking.UpdatedAt = DateTime.UtcNow;

        try
        {
            await _db.SaveChangesAsync(cancellationToken);
            return ServiceResult.Ok();
        }
        catch (DbUpdateConcurrencyException)
        {
            return ServiceResult.Fail(
                "This booking was modified by another administrator. Please reload the page and try again.");
        }
    }

    public async Task<AdminDashboardViewModel> GetDashboardStatsAsync(CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var in30Days = today.AddDays(30);

        var totalBookings = await _db.Bookings.CountAsync(cancellationToken);
        var pending = await _db.Bookings.CountAsync(b => b.Status == BookingStatus.Pending, cancellationToken);
        var confirmed = await _db.Bookings.CountAsync(b => b.Status == BookingStatus.Confirmed, cancellationToken);
        var rejected = await _db.Bookings.CountAsync(b => b.Status == BookingStatus.Rejected, cancellationToken);
        var completed = await _db.Bookings.CountAsync(b => b.Status == BookingStatus.Completed, cancellationToken);
        var totalCustomers = await _db.Customers.CountAsync(cancellationToken);
        var unreadMessages = await _db.ContactMessages.CountAsync(m => !m.IsRead, cancellationToken);

        var recent = await _db.Bookings
            .AsNoTracking()
            .Include(b => b.Customer)
            .Include(b => b.Package)
            .OrderByDescending(b => b.CreatedAt)
            .Take(6)
            .ToListAsync(cancellationToken);

        var upcoming = await _db.Bookings
            .AsNoTracking()
            .Include(b => b.Customer)
            .Include(b => b.Package)
            .Where(b => b.Status == BookingStatus.Confirmed &&
                        b.EventDate >= today &&
                        b.EventDate <= in30Days)
            .OrderBy(b => b.EventDate)
            .Take(10)
            .ToListAsync(cancellationToken);

        return new AdminDashboardViewModel
        {
            TotalBookings = totalBookings,
            PendingBookings = pending,
            ConfirmedBookings = confirmed,
            RejectedBookings = rejected,
            CompletedBookings = completed,
            TotalCustomers = totalCustomers,
            UnreadMessages = unreadMessages,
            RecentBookings = recent,
            UpcomingConfirmedEvents = upcoming
        };
    }

    public async Task<byte[]> ExportBookingsCsvAsync(
        BookingFilterViewModel filter,
        CancellationToken cancellationToken = default)
    {
        var bookings = await BuildFilteredQuery(filter).ToListAsync(cancellationToken);

        var headers = new[]
        {
            "BookingReference", "Status", "CustomerName", "CustomerEmail", "CustomerPhone",
            "EventType", "EventDate", "Guests", "PackageName", "EstimatedAmountINR",
            "EventAddress", "AdditionalRequirements", "CreatedAtUTC"
        };

        return CsvExportHelper.BuildCsv(headers, bookings, b =>
        [
            b.BookingReference,
            b.Status.ToString(),
            b.Customer?.Name,
            b.Customer?.Email,
            b.Customer?.Phone,
            b.EventType,
            b.EventDate.ToString("yyyy-MM-dd"),
            b.Guests.ToString(),
            b.Package?.PackageName,
            (b.Guests * (b.Package?.Price ?? 0m)).ToString("F2"),
            b.Address,
            b.AdditionalRequirements,
            b.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss")
        ]);
    }

    private IQueryable<Booking> BuildFilteredQuery(BookingFilterViewModel filter)
    {
        var query = _db.Bookings
            .AsNoTracking()
            .Include(b => b.Customer)
            .Include(b => b.Package)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var term = filter.Search.Trim();
            query = query.Where(b =>
                b.BookingReference.Contains(term) ||
                b.EventType.Contains(term) ||
                (b.Customer != null && (b.Customer.Name.Contains(term) || b.Customer.Email.Contains(term))));
        }

        if (filter.Status.HasValue)
        {
            query = query.Where(b => b.Status == filter.Status.Value);
        }

        if (filter.FromDate.HasValue)
        {
            query = query.Where(b => b.EventDate >= filter.FromDate.Value);
        }

        if (filter.ToDate.HasValue)
        {
            query = query.Where(b => b.EventDate <= filter.ToDate.Value);
        }

        query = filter.SortBy switch
        {
            "created_asc" => query.OrderBy(b => b.CreatedAt),
            "event_asc" => query.OrderBy(b => b.EventDate).ThenByDescending(b => b.CreatedAt),
            "event_desc" => query.OrderByDescending(b => b.EventDate).ThenByDescending(b => b.CreatedAt),
            _ => query.OrderByDescending(b => b.CreatedAt)
        };

        return query;
    }
}
