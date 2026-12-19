using CateringSystem.Data;
using CateringSystem.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace CateringSystem.Services;

public class CustomerService : ICustomerService
{
    private readonly ApplicationDbContext _db;

    public CustomerService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResult<CustomerListItemViewModel>> GetCustomersAsync(
        string? search,
        int page,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        var query = _db.Customers.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(c =>
                c.Name.Contains(term) ||
                c.Email.Contains(term) ||
                c.Phone.Contains(term));
        }

        var total = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(c => c.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new CustomerListItemViewModel
            {
                CustomerId = c.CustomerId,
                Name = c.Name,
                Email = c.Email,
                Phone = c.Phone,
                CreatedAt = c.CreatedAt,
                BookingCount = c.Bookings.Count
            })
            .ToListAsync(cancellationToken);

        return new PagedResult<CustomerListItemViewModel>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = total
        };
    }

    public async Task<CustomerDetailsViewModel?> GetCustomerDetailsAsync(
        int customerId,
        CancellationToken cancellationToken = default)
    {
        var customer = await _db.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CustomerId == customerId, cancellationToken);

        if (customer is null)
        {
            return null;
        }

        var bookings = await _db.Bookings
            .AsNoTracking()
            .Include(b => b.Package)
            .Where(b => b.CustomerId == customerId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync(cancellationToken);

        return new CustomerDetailsViewModel
        {
            Customer = customer,
            Bookings = bookings
        };
    }
}
