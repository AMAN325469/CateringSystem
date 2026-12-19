using CateringSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace CateringSystem.Data;

/// <summary>
/// Seeds fictional demonstration customers, bookings, and a contact message in Development only.
/// </summary>
public static class DemoDataSeeder
{
    public static async Task SeedDemoDataAsync(
        ApplicationDbContext db,
        IConfiguration configuration,
        IHostEnvironment environment,
        ILogger logger,
        CancellationToken cancellationToken = default)
    {
        if (!environment.IsDevelopment())
        {
            return;
        }

        if (!configuration.GetValue<bool>("Seed:DemoData"))
        {
            return;
        }

        if (await db.Customers.AnyAsync(cancellationToken) || await db.Bookings.AnyAsync(cancellationToken))
        {
            return;
        }

        var c1 = new Customer
        {
            Name = "Demo Customer One",
            Email = "customer1@example.com",
            Phone = "9000000001",
            Address = "14 Civil Lines, Ghaziabad, UP"
        };
        var c2 = new Customer
        {
            Name = "Demo Customer Two",
            Email = "customer2@example.com",
            Phone = "9000000002",
            Address = "88 Raj Nagar, Ghaziabad, UP"
        };
        var c3 = new Customer
        {
            Name = "Demo Customer Three",
            Email = "customer3@example.com",
            Phone = "9000000003",
            Address = "22 Indirapuram, Ghaziabad, UP"
        };

        db.Customers.AddRange(c1, c2, c3);
        await db.SaveChangesAsync(cancellationToken);

        var today = DateOnly.FromDateTime(DateTime.Today);

        db.Bookings.AddRange(
            new Booking
            {
                BookingReference = $"BMC-{DateTime.UtcNow:yyyyMMdd}-1001",
                CustomerId = c1.CustomerId,
                PackageId = 2,
                EventType = "Wedding",
                EventDate = today.AddDays(21),
                Guests = 220,
                Address = "Grand Lawn Banquet, NH-24, Ghaziabad",
                AdditionalRequirements = "Jain counter required for 25 guests.",
                Status = BookingStatus.Pending
            },
            new Booking
            {
                BookingReference = $"BMC-{DateTime.UtcNow:yyyyMMdd}-1002",
                CustomerId = c2.CustomerId,
                PackageId = 1,
                EventType = "Corporate event",
                EventDate = today.AddDays(10),
                Guests = 90,
                Address = "Tech Park Auditorium, Sector 62, Noida",
                AdditionalRequirements = "Tea & snacks service at 11:00 AM.",
                Status = BookingStatus.Confirmed
            },
            new Booking
            {
                BookingReference = $"BMC-{DateTime.UtcNow:yyyyMMdd}-1003",
                CustomerId = c3.CustomerId,
                PackageId = 3,
                EventType = "Anniversary",
                EventDate = today.AddDays(5),
                Guests = 350,
                Address = "Royal Courtyard, Kaushambi, Ghaziabad",
                AdditionalRequirements = "Live chaat and kulfi counter.",
                Status = BookingStatus.Completed
            },
            new Booking
            {
                BookingReference = $"BMC-{DateTime.UtcNow:yyyyMMdd}-1004",
                CustomerId = c1.CustomerId,
                PackageId = 1,
                EventType = "Birthday",
                EventDate = today.AddDays(40),
                Guests = 60,
                Address = "14 Civil Lines, Ghaziabad, UP",
                AdditionalRequirements = "Evening garden setup.",
                Status = BookingStatus.Rejected
            }
        );

        db.ContactMessages.Add(new ContactMessage
        {
            Name = "Demo Visitor",
            Email = "visitor@example.com",
            Phone = "9000000004",
            Message = "Could you share tasting availability for a 250-guest wedding reception next month?",
            IsRead = false
        });

        await db.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Seeded Development demo data (3 customers, 4 bookings, 1 contact message).");
    }
}
