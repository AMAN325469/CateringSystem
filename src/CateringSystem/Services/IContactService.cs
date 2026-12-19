using CateringSystem.Models;
using CateringSystem.ViewModels;

namespace CateringSystem.Services;

/// <summary>
/// Manages public contact inquiries and admin inbox operations.
/// </summary>
public interface IContactService
{
    Task SaveMessageAsync(ContactViewModel model, CancellationToken cancellationToken = default);
    Task<PagedResult<ContactMessage>> GetMessagesAsync(bool? unreadOnly, int page, int pageSize = 10, CancellationToken cancellationToken = default);
    Task<ServiceResult> ToggleReadAsync(int messageId, CancellationToken cancellationToken = default);
    Task<ServiceResult> DeleteMessageAsync(int messageId, CancellationToken cancellationToken = default);
}
