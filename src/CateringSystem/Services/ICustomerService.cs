using CateringSystem.ViewModels;

namespace CateringSystem.Services;

/// <summary>
/// Provides customer directory and booking history queries for administrators.
/// </summary>
public interface ICustomerService
{
    Task<PagedResult<CustomerListItemViewModel>> GetCustomersAsync(
        string? search,
        int page,
        int pageSize = 10,
        CancellationToken cancellationToken = default);

    Task<CustomerDetailsViewModel?> GetCustomerDetailsAsync(
        int customerId,
        CancellationToken cancellationToken = default);
}
