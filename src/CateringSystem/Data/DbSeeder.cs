using CateringSystem.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CateringSystem.Data;

/// <summary>
/// Seeds the initial administrator account from configuration / user-secrets.
/// </summary>
public static class DbSeeder
{
    public const string DocumentedDevPassword = "Admin" + "@123";

    public static async Task SeedAdminAsync(
        ApplicationDbContext db,
        IConfiguration configuration,
        IHostEnvironment environment,
        ILogger logger,
        CancellationToken cancellationToken = default)
    {
        var username = configuration["AdminSeed:Username"]?.Trim() ?? "admin";
        var email = configuration["AdminSeed:Email"]?.Trim() ?? "admin@rasoiroyale.example.com";
        var fullName = configuration["AdminSeed:FullName"]?.Trim() ?? "System Administrator";
        var password = configuration["AdminSeed:Password"];

        if (environment.IsProduction() && string.Equals(password, DocumentedDevPassword, StringComparison.Ordinal))
        {
            throw new InvalidOperationException(
                "Refusing to start in Production with the documented local-development AdminSeed:Password.");
        }

        if (await db.Admins.AnyAsync(cancellationToken))
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning(
                "No Admin account exists and AdminSeed:Password is not configured. Skipping admin seed.");
            return;
        }

        var hasher = new PasswordHasher<Admin>();
        var admin = new Admin
        {
            Username = username,
            FullName = fullName,
            Email = email,
            IsActive = true
        };
        admin.PasswordHash = hasher.HashPassword(admin, password);

        db.Admins.Add(admin);
        await db.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Seeded initial Admin user '{Username}'.", username);
    }
}
