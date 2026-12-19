using CateringSystem.Services;
using CateringSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CateringSystem.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class CategoriesController : Controller
{
    private readonly ICatalogService _catalogService;

    public CategoriesController(ICatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var categories = await _catalogService.GetAllCategoriesWithCountsAsync(cancellationToken);
        return View(categories);
    }

    public IActionResult Create() => View("Form", new CategoryFormViewModel());

    [HttpPost]
    public async Task<IActionResult> Create(CategoryFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        var result = await _catalogService.SaveCategoryAsync(model, cancellationToken);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Could not save category.");
            return View("Form", model);
        }

        TempData["Success"] = "Category created successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var cat = await _catalogService.GetCategoryByIdAsync(id, cancellationToken);
        if (cat is null)
        {
            return NotFound();
        }

        return View("Form", new CategoryFormViewModel
        {
            CategoryId = cat.CategoryId,
            CategoryName = cat.CategoryName
        });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(CategoryFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        var result = await _catalogService.SaveCategoryAsync(model, cancellationToken);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Could not update category.");
            return View("Form", model);
        }

        TempData["Success"] = "Category updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await _catalogService.DeleteCategoryAsync(id, cancellationToken);
        if (!result.Succeeded)
        {
            TempData["Error"] = result.ErrorMessage ?? "Could not delete category.";
        }
        else
        {
            TempData["Success"] = "Category deleted.";
        }

        return RedirectToAction(nameof(Index));
    }
}
