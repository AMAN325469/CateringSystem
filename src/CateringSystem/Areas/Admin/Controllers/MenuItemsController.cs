using CateringSystem.Services;
using CateringSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CateringSystem.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class MenuItemsController : Controller
{
    private readonly ICatalogService _catalogService;

    public MenuItemsController(ICatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    public async Task<IActionResult> Index(int? categoryId, CancellationToken cancellationToken)
    {
        ViewBag.Categories = await _catalogService.GetAllCategoriesWithCountsAsync(cancellationToken);
        ViewBag.SelectedCategoryId = categoryId;
        var items = await _catalogService.GetMenuItemsAsync(categoryId, cancellationToken);
        return View(items);
    }

    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        var vm = new MenuItemFormViewModel
        {
            Categories = await _catalogService.GetAllCategoriesWithCountsAsync(cancellationToken)
        };
        return View("Form", vm);
    }

    [HttpPost]
    public async Task<IActionResult> Create(MenuItemFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            model.Categories = await _catalogService.GetAllCategoriesWithCountsAsync(cancellationToken);
            return View("Form", model);
        }

        var result = await _catalogService.SaveMenuItemAsync(model, cancellationToken);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Could not create menu item.");
            model.Categories = await _catalogService.GetAllCategoriesWithCountsAsync(cancellationToken);
            return View("Form", model);
        }

        TempData["Success"] = "Menu item created successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var item = await _catalogService.GetMenuItemByIdAsync(id, cancellationToken);
        if (item is null)
        {
            return NotFound();
        }

        var vm = new MenuItemFormViewModel
        {
            MenuItemId = item.MenuItemId,
            CategoryId = item.CategoryId,
            ItemName = item.ItemName,
            Description = item.Description,
            Price = item.Price,
            IsAvailable = item.IsAvailable,
            ExistingImagePath = item.ImagePath,
            Categories = await _catalogService.GetAllCategoriesWithCountsAsync(cancellationToken)
        };
        return View("Form", vm);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(MenuItemFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            model.Categories = await _catalogService.GetAllCategoriesWithCountsAsync(cancellationToken);
            return View("Form", model);
        }

        var result = await _catalogService.SaveMenuItemAsync(model, cancellationToken);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Could not update menu item.");
            model.Categories = await _catalogService.GetAllCategoriesWithCountsAsync(cancellationToken);
            return View("Form", model);
        }

        TempData["Success"] = "Menu item updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> ToggleAvailability(int id, CancellationToken cancellationToken)
    {
        var result = await _catalogService.ToggleMenuItemAvailabilityAsync(id, cancellationToken);
        TempData[result.Succeeded ? "Success" : "Error"] =
            result.Succeeded ? "Menu item availability updated." : (result.ErrorMessage ?? "Action failed.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await _catalogService.DeleteMenuItemAsync(id, cancellationToken);
        TempData[result.Succeeded ? "Success" : "Error"] =
            result.Succeeded ? "Menu item deleted." : (result.ErrorMessage ?? "Could not delete menu item.");
        return RedirectToAction(nameof(Index));
    }
}
