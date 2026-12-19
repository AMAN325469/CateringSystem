using CateringSystem.Data;
using CateringSystem.Models;
using CateringSystem.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace CateringSystem.Services;

public class CatalogService : ICatalogService
{
    private readonly ApplicationDbContext _db;
    private readonly IFileUploadService _uploadService;

    public CatalogService(ApplicationDbContext db, IFileUploadService uploadService)
    {
        _db = db;
        _uploadService = uploadService;
    }

    public async Task<HomeViewModel> GetHomeViewModelAsync(CancellationToken cancellationToken = default)
    {
        var services = await _db.Services
            .AsNoTracking()
            .Where(s => s.IsActive)
            .OrderBy(s => s.ServiceId)
            .Take(4)
            .ToListAsync(cancellationToken);

        var packages = (await _db.Packages
            .AsNoTracking()
            .Where(p => p.IsActive)
            .ToListAsync(cancellationToken))
            .OrderBy(p => p.Price)
            .Take(3)
            .ToList();

        var dishes = await _db.MenuItems
            .AsNoTracking()
            .Include(m => m.Category)
            .Where(m => m.IsAvailable)
            .OrderBy(m => m.MenuItemId)
            .Take(6)
            .ToListAsync(cancellationToken);

        return new HomeViewModel
        {
            FeaturedServices = services,
            PopularPackages = packages,
            HighlightedDishes = dishes
        };
    }

    public async Task<IReadOnlyList<Service>> GetActiveServicesAsync(CancellationToken cancellationToken = default) =>
        await _db.Services
            .AsNoTracking()
            .Where(s => s.IsActive)
            .OrderBy(s => s.ServiceId)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Package>> GetActivePackagesAsync(CancellationToken cancellationToken = default) =>
        (await _db.Packages
            .AsNoTracking()
            .Where(p => p.IsActive)
            .ToListAsync(cancellationToken))
            .OrderBy(p => p.Price)
            .ToList();

    public async Task<MenuViewModel> GetPublicMenuAsync(int? categoryId, CancellationToken cancellationToken = default)
    {
        var categories = await _db.Categories
            .AsNoTracking()
            .OrderBy(c => c.CategoryId)
            .ToListAsync(cancellationToken);

        var itemsQuery = _db.MenuItems
            .AsNoTracking()
            .Include(m => m.Category)
            .AsQueryable();

        if (categoryId.HasValue && categoryId.Value > 0)
        {
            itemsQuery = itemsQuery.Where(m => m.CategoryId == categoryId.Value);
        }

        var items = await itemsQuery
            .OrderBy(m => m.CategoryId)
            .ThenBy(m => m.ItemName)
            .ToListAsync(cancellationToken);

        return new MenuViewModel
        {
            Categories = categories,
            SelectedCategoryId = categoryId,
            Items = items
        };
    }

    // Categories
    public async Task<IReadOnlyList<Category>> GetAllCategoriesWithCountsAsync(CancellationToken cancellationToken = default) =>
        await _db.Categories
            .AsNoTracking()
            .Include(c => c.MenuItems)
            .OrderBy(c => c.CategoryName)
            .ToListAsync(cancellationToken);

    public async Task<Category?> GetCategoryByIdAsync(int categoryId, CancellationToken cancellationToken = default) =>
        await _db.Categories.AsNoTracking().FirstOrDefaultAsync(c => c.CategoryId == categoryId, cancellationToken);

    public async Task<ServiceResult> SaveCategoryAsync(CategoryFormViewModel model, CancellationToken cancellationToken = default)
    {
        var name = model.CategoryName.Trim();
        var exists = await _db.Categories.AnyAsync(
            c => c.CategoryName.ToLower() == name.ToLower() && c.CategoryId != model.CategoryId,
            cancellationToken);

        if (exists)
        {
            return ServiceResult.Fail($"A category named '{name}' already exists.");
        }

        if (model.CategoryId == 0)
        {
            _db.Categories.Add(new Category { CategoryName = name });
        }
        else
        {
            var entity = await _db.Categories.FirstOrDefaultAsync(c => c.CategoryId == model.CategoryId, cancellationToken);
            if (entity is null)
            {
                return ServiceResult.Fail("Category not found.");
            }
            entity.CategoryName = name;
        }

        await _db.SaveChangesAsync(cancellationToken);
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> DeleteCategoryAsync(int categoryId, CancellationToken cancellationToken = default)
    {
        var entity = await _db.Categories.FirstOrDefaultAsync(c => c.CategoryId == categoryId, cancellationToken);
        if (entity is null)
        {
            return ServiceResult.Fail("Category not found.");
        }

        var hasItems = await _db.MenuItems.AnyAsync(m => m.CategoryId == categoryId, cancellationToken);
        if (hasItems)
        {
            return ServiceResult.Fail("Cannot delete this category because it still contains menu items. Move or delete those items first.");
        }

        _db.Categories.Remove(entity);
        await _db.SaveChangesAsync(cancellationToken);
        return ServiceResult.Ok();
    }

    // Menu Items
    public async Task<IReadOnlyList<MenuItem>> GetMenuItemsAsync(int? categoryId, CancellationToken cancellationToken = default)
    {
        var query = _db.MenuItems.AsNoTracking().Include(m => m.Category).AsQueryable();
        if (categoryId.HasValue && categoryId.Value > 0)
        {
            query = query.Where(m => m.CategoryId == categoryId.Value);
        }

        return await query.OrderBy(m => m.CategoryId).ThenBy(m => m.ItemName).ToListAsync(cancellationToken);
    }

    public async Task<MenuItem?> GetMenuItemByIdAsync(int menuItemId, CancellationToken cancellationToken = default) =>
        await _db.MenuItems.AsNoTracking().FirstOrDefaultAsync(m => m.MenuItemId == menuItemId, cancellationToken);

    public async Task<ServiceResult> SaveMenuItemAsync(MenuItemFormViewModel model, CancellationToken cancellationToken = default)
    {
        var name = model.ItemName.Trim();
        var duplicate = await _db.MenuItems.AnyAsync(
            m => m.CategoryId == model.CategoryId &&
                 m.ItemName.ToLower() == name.ToLower() &&
                 m.MenuItemId != model.MenuItemId,
            cancellationToken);

        if (duplicate)
        {
            return ServiceResult.Fail($"The dish '{name}' already exists in the selected category.");
        }

        string? uploadedPath = null;
        if (model.ImageFile is not null && model.ImageFile.Length > 0)
        {
            var upload = await _uploadService.SaveImageAsync(model.ImageFile, "menu", cancellationToken);
            if (!upload.Succeeded)
            {
                return ServiceResult.Fail(upload.ErrorMessage ?? "Image upload failed.");
            }
            uploadedPath = upload.RelativePath;
        }

        if (model.MenuItemId == 0)
        {
            var item = new MenuItem
            {
                CategoryId = model.CategoryId,
                ItemName = name,
                Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim(),
                Price = model.Price,
                IsAvailable = model.IsAvailable,
                ImagePath = uploadedPath
            };
            _db.MenuItems.Add(item);
        }
        else
        {
            var item = await _db.MenuItems.FirstOrDefaultAsync(m => m.MenuItemId == model.MenuItemId, cancellationToken);
            if (item is null)
            {
                if (uploadedPath is not null)
                {
                    _uploadService.DeleteImageIfUploaded(uploadedPath);
                }
                return ServiceResult.Fail("Menu item not found.");
            }

            var oldImage = item.ImagePath;
            item.CategoryId = model.CategoryId;
            item.ItemName = name;
            item.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
            item.Price = model.Price;
            item.IsAvailable = model.IsAvailable;
            if (uploadedPath is not null)
            {
                item.ImagePath = uploadedPath;
                _uploadService.DeleteImageIfUploaded(oldImage);
            }
        }

        await _db.SaveChangesAsync(cancellationToken);
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> ToggleMenuItemAvailabilityAsync(int menuItemId, CancellationToken cancellationToken = default)
    {
        var item = await _db.MenuItems.FirstOrDefaultAsync(m => m.MenuItemId == menuItemId, cancellationToken);
        if (item is null)
        {
            return ServiceResult.Fail("Menu item not found.");
        }

        item.IsAvailable = !item.IsAvailable;
        await _db.SaveChangesAsync(cancellationToken);
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> DeleteMenuItemAsync(int menuItemId, CancellationToken cancellationToken = default)
    {
        var item = await _db.MenuItems.FirstOrDefaultAsync(m => m.MenuItemId == menuItemId, cancellationToken);
        if (item is null)
        {
            return ServiceResult.Fail("Menu item not found.");
        }

        var imagePath = item.ImagePath;
        _db.MenuItems.Remove(item);
        await _db.SaveChangesAsync(cancellationToken);
        _uploadService.DeleteImageIfUploaded(imagePath);
        return ServiceResult.Ok();
    }

    // Packages
    public async Task<IReadOnlyList<Package>> GetAllPackagesAsync(CancellationToken cancellationToken = default) =>
        (await _db.Packages
            .AsNoTracking()
            .Include(p => p.Bookings)
            .ToListAsync(cancellationToken))
            .OrderBy(p => p.Price)
            .ToList();

    public async Task<Package?> GetPackageByIdAsync(int packageId, CancellationToken cancellationToken = default) =>
        await _db.Packages.AsNoTracking().FirstOrDefaultAsync(p => p.PackageId == packageId, cancellationToken);

    public async Task<ServiceResult> SavePackageAsync(PackageFormViewModel model, CancellationToken cancellationToken = default)
    {
        var name = model.PackageName.Trim();
        var duplicate = await _db.Packages.AnyAsync(
            p => p.PackageName.ToLower() == name.ToLower() && p.PackageId != model.PackageId,
            cancellationToken);

        if (duplicate)
        {
            return ServiceResult.Fail($"A package named '{name}' already exists.");
        }

        if (model.PackageId == 0)
        {
            _db.Packages.Add(new Package
            {
                PackageName = name,
                Description = model.Description.Trim(),
                Price = model.Price,
                MinGuests = model.MinGuests,
                MaxGuests = model.MaxGuests,
                IsActive = model.IsActive
            });
        }
        else
        {
            var entity = await _db.Packages.FirstOrDefaultAsync(p => p.PackageId == model.PackageId, cancellationToken);
            if (entity is null)
            {
                return ServiceResult.Fail("Package not found.");
            }
            entity.PackageName = name;
            entity.Description = model.Description.Trim();
            entity.Price = model.Price;
            entity.MinGuests = model.MinGuests;
            entity.MaxGuests = model.MaxGuests;
            entity.IsActive = model.IsActive;
        }

        await _db.SaveChangesAsync(cancellationToken);
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> TogglePackageActiveAsync(int packageId, CancellationToken cancellationToken = default)
    {
        var entity = await _db.Packages.FirstOrDefaultAsync(p => p.PackageId == packageId, cancellationToken);
        if (entity is null)
        {
            return ServiceResult.Fail("Package not found.");
        }

        entity.IsActive = !entity.IsActive;
        await _db.SaveChangesAsync(cancellationToken);
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> DeletePackageAsync(int packageId, CancellationToken cancellationToken = default)
    {
        var entity = await _db.Packages.FirstOrDefaultAsync(p => p.PackageId == packageId, cancellationToken);
        if (entity is null)
        {
            return ServiceResult.Fail("Package not found.");
        }

        var hasBookings = await _db.Bookings.AnyAsync(b => b.PackageId == packageId, cancellationToken);
        if (hasBookings)
        {
            return ServiceResult.Fail("Cannot delete this package because existing bookings reference it. You can deactivate it instead.");
        }

        _db.Packages.Remove(entity);
        await _db.SaveChangesAsync(cancellationToken);
        return ServiceResult.Ok();
    }

    // Services
    public async Task<IReadOnlyList<Service>> GetAllServicesAsync(CancellationToken cancellationToken = default) =>
        await _db.Services.AsNoTracking().OrderBy(s => s.ServiceId).ToListAsync(cancellationToken);

    public async Task<Service?> GetServiceByIdAsync(int serviceId, CancellationToken cancellationToken = default) =>
        await _db.Services.AsNoTracking().FirstOrDefaultAsync(s => s.ServiceId == serviceId, cancellationToken);

    public async Task<ServiceResult> SaveServiceAsync(ServiceFormViewModel model, CancellationToken cancellationToken = default)
    {
        var name = model.ServiceName.Trim();
        var duplicate = await _db.Services.AnyAsync(
            s => s.ServiceName.ToLower() == name.ToLower() && s.ServiceId != model.ServiceId,
            cancellationToken);

        if (duplicate)
        {
            return ServiceResult.Fail($"A service named '{name}' already exists.");
        }

        string? uploadedPath = null;
        if (model.ImageFile is not null && model.ImageFile.Length > 0)
        {
            var upload = await _uploadService.SaveImageAsync(model.ImageFile, "services", cancellationToken);
            if (!upload.Succeeded)
            {
                return ServiceResult.Fail(upload.ErrorMessage ?? "Image upload failed.");
            }
            uploadedPath = upload.RelativePath;
        }

        if (model.ServiceId == 0)
        {
            _db.Services.Add(new Service
            {
                ServiceName = name,
                Description = model.Description.Trim(),
                IsActive = model.IsActive,
                ImagePath = uploadedPath
            });
        }
        else
        {
            var entity = await _db.Services.FirstOrDefaultAsync(s => s.ServiceId == model.ServiceId, cancellationToken);
            if (entity is null)
            {
                if (uploadedPath is not null)
                {
                    _uploadService.DeleteImageIfUploaded(uploadedPath);
                }
                return ServiceResult.Fail("Service not found.");
            }

            var oldImage = entity.ImagePath;
            entity.ServiceName = name;
            entity.Description = model.Description.Trim();
            entity.IsActive = model.IsActive;
            if (uploadedPath is not null)
            {
                entity.ImagePath = uploadedPath;
                _uploadService.DeleteImageIfUploaded(oldImage);
            }
        }

        await _db.SaveChangesAsync(cancellationToken);
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> DeleteServiceAsync(int serviceId, CancellationToken cancellationToken = default)
    {
        var entity = await _db.Services.FirstOrDefaultAsync(s => s.ServiceId == serviceId, cancellationToken);
        if (entity is null)
        {
            return ServiceResult.Fail("Service not found.");
        }

        var imagePath = entity.ImagePath;
        _db.Services.Remove(entity);
        await _db.SaveChangesAsync(cancellationToken);
        _uploadService.DeleteImageIfUploaded(imagePath);
        return ServiceResult.Ok();
    }
}
