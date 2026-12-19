using CateringSystem.Models;
using CateringSystem.ViewModels;

namespace CateringSystem.Services;

/// <summary>
/// Handles admin authentication, lockout, and password management.
/// </summary>
public interface IAdminAuthService
{
    Task<(bool Succeeded, Admin? Admin, bool IsLockedOut, string? ErrorMessage)> AuthenticateAsync(
        string username,
        string password,
        CancellationToken cancellationToken = default);

    Task<ServiceResult> ChangePasswordAsync(
        int adminId,
        string currentPassword,
        string newPassword,
        CancellationToken cancellationToken = default);
}
