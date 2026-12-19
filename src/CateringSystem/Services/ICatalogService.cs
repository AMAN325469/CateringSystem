using CateringSystem.Models;
using CateringSystem.ViewModels;

namespace CateringSystem.Services;

/// <summary>
/// Manages public catalog queries and admin CRUD for categories, menu items, packages, and services.
/// </summary>
public interface ICatalogService
{
    // Public queries
    Task<HomeViewModel> GetHomeViewModelAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Service>> GetActiveServicesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Package>> GetActivePackagesAsync(CancellationToken cancellationToken = default);
    Task<MenuViewModel> GetPublicMenuAsync(int? categoryId, CancellationToken cancellationToken = default);

    // Categories
    Task<IReadOnlyList<Category>> GetAllCategoriesWithCountsAsync(CancellationToken cancellationToken = default);
    Task<Category?> GetCategoryByIdAsync(int categoryId, CancellationToken cancellationToken = default);
    Task<ServiceResult> SaveCategoryAsync(CategoryFormViewModel model, CancellationToken cancellationToken = default);
    Task<ServiceResult> DeleteCategoryAsync(int categoryId, CancellationToken cancellationToken = default);

    // Menu Items
    Task<IReadOnlyList<MenuItem>> GetMenuItemsAsync(int? categoryId, CancellationToken cancellationToken = default);
    Task<MenuItem?> GetMenuItemByIdAsync(int menuItemId, CancellationToken cancellationToken = default);
    Task<ServiceResult> SaveMenuItemAsync(MenuItemFormViewModel model, CancellationToken cancellationToken = default);
    Task<ServiceResult> ToggleMenuItemAvailabilityAsync(int menuItemId, CancellationToken cancellationToken = default);
    Task<ServiceResult> DeleteMenuItemAsync(int menuItemId, CancellationToken cancellationToken = default);

    // Packages
    Task<IReadOnlyList<Package>> GetAllPackagesAsync(CancellationToken cancellationToken = default);
    Task<Package?> GetPackageByIdAsync(int packageId, CancellationToken cancellationToken = default);
    Task<ServiceResult> SavePackageAsync(PackageFormViewModel model, CancellationToken cancellationToken = default);
    Task<ServiceResult> TogglePackageActiveAsync(int packageId, CancellationToken cancellationToken = default);
    Task<ServiceResult> DeletePackageAsync(int packageId, CancellationToken cancellationToken = default);

    // Services
    Task<IReadOnlyList<Service>> GetAllServicesAsync(CancellationToken cancellationToken = default);
    Task<Service?> GetServiceByIdAsync(int serviceId, CancellationToken cancellationToken = default);
    Task<ServiceResult> SaveServiceAsync(ServiceFormViewModel model, CancellationToken cancellationToken = default);
    Task<ServiceResult> DeleteServiceAsync(int serviceId, CancellationToken cancellationToken = default);
}
