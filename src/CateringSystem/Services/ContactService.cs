using CateringSystem.Data;
using CateringSystem.Models;
using CateringSystem.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace CateringSystem.Services;

public class ContactService : IContactService
{
    private readonly ApplicationDbContext _db;

    public ContactService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task SaveMessageAsync(ContactViewModel model, CancellationToken cancellationToken = default)
    {
        var entity = new ContactMessage
        {
            Name = model.Name.Trim(),
            Email = model.Email.Trim().ToLowerInvariant(),
            Phone = string.IsNullOrWhiteSpace(model.Phone) ? null : model.Phone.Trim(),
            Message = model.Message.Trim(),
            IsRead = false
        };

        _db.ContactMessages.Add(entity);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<PagedResult<ContactMessage>> GetMessagesAsync(
        bool? unreadOnly,
        int page,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        var query = _db.ContactMessages.AsNoTracking();

        if (unreadOnly == true)
        {
            query = query.Where(m => !m.IsRead);
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(m => m.IsRead)
            .ThenByDescending(m => m.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<ContactMessage>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = total
        };
    }

    public async Task<ServiceResult> ToggleReadAsync(int messageId, CancellationToken cancellationToken = default)
    {
        var msg = await _db.ContactMessages.FirstOrDefaultAsync(m => m.MessageId == messageId, cancellationToken);
        if (msg is null)
        {
            return ServiceResult.Fail("Message not found.");
        }

        msg.IsRead = !msg.IsRead;
        await _db.SaveChangesAsync(cancellationToken);
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> DeleteMessageAsync(int messageId, CancellationToken cancellationToken = default)
    {
        var msg = await _db.ContactMessages.FirstOrDefaultAsync(m => m.MessageId == messageId, cancellationToken);
        if (msg is null)
        {
            return ServiceResult.Fail("Message not found.");
        }

        _db.ContactMessages.Remove(msg);
        await _db.SaveChangesAsync(cancellationToken);
        return ServiceResult.Ok();
    }
}
