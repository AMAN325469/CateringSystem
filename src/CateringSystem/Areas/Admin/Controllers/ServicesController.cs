using CateringSystem.Services;
using CateringSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CateringSystem.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class ServicesController : Controller
{
    private readonly ICatalogService _catalogService;

    public ServicesController(ICatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var services = await _catalogService.GetAllServicesAsync(cancellationToken);
        return View(services);
    }

    public IActionResult Create() => View("Form", new ServiceFormViewModel());

    [HttpPost]
    public async Task<IActionResult> Create(ServiceFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        var result = await _catalogService.SaveServiceAsync(model, cancellationToken);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Could not create service.");
            return View("Form", model);
        }

        TempData["Success"] = "Service created successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var service = await _catalogService.GetServiceByIdAsync(id, cancellationToken);
        if (service is null)
        {
            return NotFound();
        }

        return View("Form", new ServiceFormViewModel
        {
            ServiceId = service.ServiceId,
            ServiceName = service.ServiceName,
            Description = service.Description,
            IsActive = service.IsActive,
            ExistingImagePath = service.ImagePath
        });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(ServiceFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        var result = await _catalogService.SaveServiceAsync(model, cancellationToken);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Could not update service.");
            return View("Form", model);
        }

        TempData["Success"] = "Service updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await _catalogService.DeleteServiceAsync(id, cancellationToken);
        TempData[result.Succeeded ? "Success" : "Error"] =
            result.Succeeded ? "Service deleted." : (result.ErrorMessage ?? "Could not delete service.");
        return RedirectToAction(nameof(Index));
    }
}
