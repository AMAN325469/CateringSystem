using CateringSystem.Services;
using CateringSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace CateringSystem.Controllers;

public class BookingController : Controller
{
    private readonly IBookingService _bookingService;
    private readonly ICatalogService _catalogService;

    public BookingController(IBookingService bookingService, ICatalogService catalogService)
    {
        _bookingService = bookingService;
        _catalogService = catalogService;
    }

    [HttpGet]
    public async Task<IActionResult> Create(int? packageId, CancellationToken cancellationToken)
    {
        var packages = await _catalogService.GetActivePackagesAsync(cancellationToken);
        var vm = new BookingCreateViewModel
        {
            PackageId = packageId,
            EventDate = DateOnly.FromDateTime(DateTime.Today.AddDays(7)),
            Guests = 100,
            AvailablePackages = packages
        };
        return View(vm);
    }

    [HttpPost]
    [EnableRateLimiting("PublicPost")]
    public async Task<IActionResult> Create(BookingCreateViewModel model, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(model.Website))
        {
            ModelState.AddModelError(string.Empty, "Unable to submit request. Please try again.");
        }

        if (!ModelState.IsValid)
        {
            model.AvailablePackages = await _catalogService.GetActivePackagesAsync(cancellationToken);
            return View(model);
        }

        var result = await _bookingService.CreateBookingAsync(model, cancellationToken);
        if (!result.Succeeded || result.Confirmation is null)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Could not create booking.");
            model.AvailablePackages = await _catalogService.GetActivePackagesAsync(cancellationToken);
            return View(model);
        }

        return RedirectToAction(nameof(Confirmation), new { reference = result.Confirmation.BookingReference });
    }

    [HttpGet]
    public async Task<IActionResult> Confirmation(string reference, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(reference))
        {
            return RedirectToAction(nameof(Create));
        }

        var vm = await _bookingService.GetConfirmationAsync(reference, cancellationToken);
        if (vm is null)
        {
            return NotFound();
        }

        return View(vm);
    }

    [HttpGet]
    public IActionResult Track() => View(new BookingTrackViewModel());

    [HttpPost]
    [EnableRateLimiting("PublicPost")]
    public async Task<IActionResult> Track(BookingTrackViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        model.Searched = true;
        model.Result = await _bookingService.TrackBookingAsync(
            model.BookingReference,
            model.Email,
            cancellationToken);

        return View(model);
    }
}
