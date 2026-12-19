using CateringSystem.Data;
using CateringSystem.Models;
using CateringSystem.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace CateringSystem.Services;

/// <summary>
/// Authenticates administrators using PBKDF2 password hashing and a 5-failure 10-minute lockout.
/// </summary>
public class AdminAuthService : IAdminAuthService
{
    public const int MaxFailedAttempts = 5;
    public static readonly TimeSpan LockoutWindow = TimeSpan.FromMinutes(10);

    private readonly ApplicationDbContext _db;
    private readonly IMemoryCache _cache;
    private readonly PasswordHasher<Admin> _hasher = new();

    public AdminAuthService(ApplicationDbContext db, IMemoryCache cache)
    {
        _db = db;
        _cache = cache;
    }

    public async Task<(bool Succeeded, Admin? Admin, bool IsLockedOut, string? ErrorMessage)> AuthenticateAsync(
        string username,
        string password,
        CancellationToken cancellationToken = default)
    {
        var normalized = username.Trim().ToLowerInvariant();
        var lockKey = $"admin-lock:{normalized}";
        var failKey = $"admin-fail:{normalized}";

        if (_cache.TryGetValue(lockKey, out DateTimeOffset lockedUntil) && lockedUntil > DateTimeOffset.UtcNow)
        {
            return (false, null, true, "Too many failed login attempts. Please try again in 10 minutes.");
        }

        var admin = await _db.Admins
            .FirstOrDefaultAsync(a => a.Username.ToLower() == normalized, cancellationToken);

        if (admin is null || !admin.IsActive)
        {
            RecordFailure(failKey, lockKey);
            return (false, null, false, "Invalid username or password.");
        }

        var verifyResult = _hasher.VerifyHashedPassword(admin, admin.PasswordHash, password);
        if (verifyResult == PasswordVerificationResult.Failed)
        {
            var isNowLocked = RecordFailure(failKey, lockKey);
            if (isNowLocked)
            {
                return (false, null, true, "Too many failed login attempts. Please try again in 10 minutes.");
            }
            return (false, null, false, "Invalid username or password.");
        }

        if (verifyResult == PasswordVerificationResult.SuccessRehashNeeded)
        {
            admin.PasswordHash = _hasher.HashPassword(admin, password);
        }

        _cache.Remove(failKey);
        _cache.Remove(lockKey);

        admin.LastLoginAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);

        return (true, admin, false, null);
    }

    public async Task<ServiceResult> ChangePasswordAsync(
        int adminId,
        string currentPassword,
        string newPassword,
        CancellationToken cancellationToken = default)
    {
        var admin = await _db.Admins.FirstOrDefaultAsync(a => a.AdminId == adminId && a.IsActive, cancellationToken);
        if (admin is null)
        {
            return ServiceResult.Fail("Administrator account not found.");
        }

        var verifyResult = _hasher.VerifyHashedPassword(admin, admin.PasswordHash, currentPassword);
        if (verifyResult == PasswordVerificationResult.Failed)
        {
            return ServiceResult.Fail("Current password is incorrect.");
        }

        admin.PasswordHash = _hasher.HashPassword(admin, newPassword);
        await _db.SaveChangesAsync(cancellationToken);
        return ServiceResult.Ok();
    }

    private bool RecordFailure(string failKey, string lockKey)
    {
        var count = _cache.GetOrCreate(failKey, entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = LockoutWindow;
            return 0;
        });

        count++;
        _cache.Set(failKey, count, LockoutWindow);

        if (count >= MaxFailedAttempts)
        {
            _cache.Set(lockKey, DateTimeOffset.UtcNow.Add(LockoutWindow), LockoutWindow);
            return true;
        }

        return false;
    }
}
