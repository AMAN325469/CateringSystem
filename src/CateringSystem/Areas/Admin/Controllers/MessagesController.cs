using CateringSystem.Services;
using CateringSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CateringSystem.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class MessagesController : Controller
{
    private readonly IContactService _contactService;

    public MessagesController(IContactService contactService)
    {
        _contactService = contactService;
    }

    public async Task<IActionResult> Index(bool? unreadOnly, int page = 1, CancellationToken cancellationToken = default)
    {
        var messages = await _contactService.GetMessagesAsync(unreadOnly, page, pageSize: 10, cancellationToken);
        return View(new ContactMessageListViewModel
        {
            UnreadOnly = unreadOnly,
            Messages = messages
        });
    }

    [HttpPost]
    public async Task<IActionResult> ToggleRead(int id, CancellationToken cancellationToken)
    {
        var result = await _contactService.ToggleReadAsync(id, cancellationToken);
        TempData[result.Succeeded ? "Success" : "Error"] =
            result.Succeeded ? "Message status updated." : (result.ErrorMessage ?? "Action failed.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await _contactService.DeleteMessageAsync(id, cancellationToken);
        TempData[result.Succeeded ? "Success" : "Error"] =
            result.Succeeded ? "Message deleted." : (result.ErrorMessage ?? "Could not delete message.");
        return RedirectToAction(nameof(Index));
    }
}
