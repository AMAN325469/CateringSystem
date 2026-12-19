using CateringSystem.Models;
using CateringSystem.Services;
using CateringSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CateringSystem.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class BookingsController : Controller
{
    private readonly IBookingService _bookingService;

    public BookingsController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    public async Task<IActionResult> Index(
        [FromQuery] BookingFilterViewModel filter,
        CancellationToken cancellationToken)
    {
        var paged = await _bookingService.GetBookingsAsync(filter, pageSize: 10, cancellationToken);
        var vm = new BookingListViewModel
        {
            Filter = filter,
            Bookings = paged
        };
        return View(vm);
    }

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var vm = await _bookingService.GetBookingDetailsAsync(id, cancellationToken);
        if (vm is null)
        {
            return NotFound();
        }
        return View(vm);
    }

    public async Task<IActionResult> Print(int id, CancellationToken cancellationToken)
    {
        var vm = await _bookingService.GetBookingDetailsAsync(id, cancellationToken);
        if (vm is null)
        {
            return NotFound();
        }
        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateStatus(
        int id,
        BookingStatus newStatus,
        string rowVersion,
        CancellationToken cancellationToken)
    {
        byte[] tokenBytes;
        try
        {
            tokenBytes = Convert.FromBase64String(rowVersion);
        }
        catch (FormatException)
        {
            TempData["Error"] = "Invalid concurrency token. Please reload the page.";
            return RedirectToAction(nameof(Details), new { id });
        }

        var result = await _bookingService.UpdateStatusAsync(id, newStatus, tokenBytes, cancellationToken);
        if (!result.Succeeded)
        {
            TempData["Error"] = result.ErrorMessage ?? "Could not update booking status.";
        }
        else
        {
            TempData["Success"] = $"Booking status updated to {newStatus}.";
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> ExportCsv(
        [FromQuery] BookingFilterViewModel filter,
        CancellationToken cancellationToken)
    {
        var csvBytes = await _bookingService.ExportBookingsCsvAsync(filter, cancellationToken);
        var fileName = $"catering-bookings-{DateTime.UtcNow:yyyyMMdd-HHmm}.csv";
        return File(csvBytes, "text/csv; charset=utf-8", fileName);
    }
}
