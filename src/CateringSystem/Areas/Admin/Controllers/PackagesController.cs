using CateringSystem.Services;
using CateringSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CateringSystem.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class PackagesController : Controller
{
    private readonly ICatalogService _catalogService;

    public PackagesController(ICatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var packages = await _catalogService.GetAllPackagesAsync(cancellationToken);
        return View(packages);
    }

    public IActionResult Create() => View("Form", new PackageFormViewModel());

    [HttpPost]
    public async Task<IActionResult> Create(PackageFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        var result = await _catalogService.SavePackageAsync(model, cancellationToken);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Could not create package.");
            return View("Form", model);
        }

        TempData["Success"] = "Package created successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var pkg = await _catalogService.GetPackageByIdAsync(id, cancellationToken);
        if (pkg is null)
        {
            return NotFound();
        }

        return View("Form", new PackageFormViewModel
        {
            PackageId = pkg.PackageId,
            PackageName = pkg.PackageName,
            Description = pkg.Description,
            Price = pkg.Price,
            MinGuests = pkg.MinGuests,
            MaxGuests = pkg.MaxGuests,
            IsActive = pkg.IsActive
        });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(PackageFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        var result = await _catalogService.SavePackageAsync(model, cancellationToken);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Could not update package.");
            return View("Form", model);
        }

        TempData["Success"] = "Package updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> ToggleActive(int id, CancellationToken cancellationToken)
    {
        var result = await _catalogService.TogglePackageActiveAsync(id, cancellationToken);
        TempData[result.Succeeded ? "Success" : "Error"] =
            result.Succeeded ? "Package status updated." : (result.ErrorMessage ?? "Action failed.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await _catalogService.DeletePackageAsync(id, cancellationToken);
        TempData[result.Succeeded ? "Success" : "Error"] =
            result.Succeeded ? "Package deleted." : (result.ErrorMessage ?? "Could not delete package.");
        return RedirectToAction(nameof(Index));
    }
}
