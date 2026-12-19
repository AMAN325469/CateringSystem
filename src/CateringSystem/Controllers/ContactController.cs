using CateringSystem.Services;
using CateringSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace CateringSystem.Controllers;

public class ContactController : Controller
{
    private readonly IContactService _contactService;

    public ContactController(IContactService contactService)
    {
        _contactService = contactService;
    }

    [HttpGet]
    public IActionResult Index() => View(new ContactViewModel());

    [HttpPost]
    [EnableRateLimiting("PublicPost")]
    public async Task<IActionResult> Index(ContactViewModel model, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(model.Website))
        {
            ModelState.AddModelError(string.Empty, "Unable to send message. Please try again.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await _contactService.SaveMessageAsync(model, cancellationToken);
        TempData["ContactSuccess"] = "Thank you for reaching out! Our catering team has received your inquiry.";
        return RedirectToAction(nameof(Index));
    }
}
