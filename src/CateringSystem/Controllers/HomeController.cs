using CateringSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace CateringSystem.Controllers;

public class HomeController : Controller
{
    private readonly ICatalogService _catalogService;

    public HomeController(ICatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var vm = await _catalogService.GetHomeViewModelAsync(cancellationToken);
        return View(vm);
    }

    public IActionResult About() => View();

    public async Task<IActionResult> Services(CancellationToken cancellationToken)
    {
        var services = await _catalogService.GetActiveServicesAsync(cancellationToken);
        return View(services);
    }

    public async Task<IActionResult> Menu(int? categoryId, CancellationToken cancellationToken)
    {
        var vm = await _catalogService.GetPublicMenuAsync(categoryId, cancellationToken);
        return View(vm);
    }

    public async Task<IActionResult> Packages(CancellationToken cancellationToken)
    {
        var packages = await _catalogService.GetActivePackagesAsync(cancellationToken);
        return View(packages);
    }

    public IActionResult Gallery() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        Response.StatusCode = StatusCodes.Status500InternalServerError;
        return View("StatusCode", 500);
    }

    [HttpGet("/Home/StatusCode/{code:int}")]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult HttpStatus(int code)
    {
        Response.StatusCode = code;
        return View("StatusCode", code);
    }
}
