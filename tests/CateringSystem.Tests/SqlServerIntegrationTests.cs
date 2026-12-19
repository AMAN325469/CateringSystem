using CateringSystem.Data;
using CateringSystem.Models;
using CateringSystem.Services;
using CateringSystem.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace CateringSystem.Tests;

public sealed class SqlServerTestFixture : IAsyncLifetime
{
    public string ConnectionString { get; } =
        Environment.GetEnvironmentVariable("CATERING_TEST_CONNECTION")
        ?? "Server=(localdb)\\MSSQLLocalDB;Database=CateringDB_Test;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";

    public ApplicationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer(ConnectionString)
            .Options;
        return new ApplicationDbContext(options);
    }

    public async Task InitializeAsync()
    {
        await using var db = CreateContext();
        await db.Database.EnsureDeletedAsync();
        await db.Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        await using var db = CreateContext();
        await db.Database.EnsureDeletedAsync();
    }
}

[Trait("Category", "Integration")]
public class SqlServerIntegrationTests : IClassFixture<SqlServerTestFixture>
{
    private readonly SqlServerTestFixture _fixture;

    public SqlServerIntegrationTests(SqlServerTestFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task CreateBooking_NewAndReturningCustomer_PersistsAndReusesCustomer()
    {
        await using var db = _fixture.CreateContext();
        var service = new BookingService(db, new BookingReferenceGenerator());

        var first = await service.CreateBookingAsync(new BookingCreateViewModel
        {
            Name = "Integration Customer",
            Email = "INTEGRATION@Example.com",
            Phone = "9876543210",
            EventType = "Wedding",
            EventDate = DateOnly.FromDateTime(DateTime.Today.AddDays(14)),
            Guests = 120,
            PackageId = 1,
            Address = "Test Venue 101"
        });

        Assert.True(first.Succeeded);
        Assert.NotNull(first.Confirmation);
        Assert.Equal(BookingStatus.Pending, first.Confirmation!.Status);

        var second = await service.CreateBookingAsync(new BookingCreateViewModel
        {
            Name = "Integration Customer Updated",
            Email = "integration@example.com",
            Phone = "9876543211",
            EventType = "Anniversary",
            EventDate = DateOnly.FromDateTime(DateTime.Today.AddDays(30)),
            Guests = 80,
            PackageId = 2,
            Address = "Test Venue 202"
        });

        Assert.True(second.Succeeded);
        Assert.Equal(1, await db.Customers.CountAsync(c => c.Email == "integration@example.com"));
        Assert.Equal(2, await db.Bookings.CountAsync());
    }

    [Fact]
    public async Task DeleteCategoryWithItems_AndPackageWithBookings_AreBlocked()
    {
        await using var db = _fixture.CreateContext();
        var catalog = new CatalogService(db, new FileUploadService(null!));

        var catResult = await catalog.DeleteCategoryAsync(1);
        Assert.False(catResult.Succeeded);

        var bookingService = new BookingService(db, new BookingReferenceGenerator());
        await bookingService.CreateBookingAsync(new BookingCreateViewModel
        {
            Name = "Restrict Customer",
            Email = "restrict@example.com",
            Phone = "9000000099",
            EventType = "Birthday",
            EventDate = DateOnly.FromDateTime(DateTime.Today.AddDays(10)),
            Guests = 50,
            PackageId = 1,
            Address = "Test Venue"
        });

        var pkgResult = await catalog.DeletePackageAsync(1);
        Assert.False(pkgResult.Succeeded);
    }

    [Fact]
    public async Task UpdateStatus_StaleRowVersion_ReturnsConcurrencyConflict()
    {
        await using var db1 = _fixture.CreateContext();
        var svc1 = new BookingService(db1, new BookingReferenceGenerator());

        var created = await svc1.CreateBookingAsync(new BookingCreateViewModel
        {
            Name = "Concurrency User",
            Email = "concurrency@example.com",
            Phone = "9000000088",
            EventType = "Corporate event",
            EventDate = DateOnly.FromDateTime(DateTime.Today.AddDays(15)),
            Guests = 100,
            PackageId = 1,
            Address = "Conference Center"
        });

        var booking = await db1.Bookings.AsNoTracking()
            .FirstAsync(b => b.BookingReference == created.Confirmation!.BookingReference);
        var staleToken = booking.RowVersion;

        var ok = await svc1.UpdateStatusAsync(booking.BookingId, BookingStatus.Confirmed, staleToken);
        Assert.True(ok.Succeeded);

        await using var db2 = _fixture.CreateContext();
        var svc2 = new BookingService(db2, new BookingReferenceGenerator());
        var conflict = await svc2.UpdateStatusAsync(booking.BookingId, BookingStatus.Completed, staleToken);
        Assert.False(conflict.Succeeded);
        Assert.Contains("modified by another administrator", conflict.ErrorMessage!, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData(9)]
    [InlineData(5001)]
    public async Task CheckConstraint_GuestsOutOfBounds_ThrowsDbUpdateException(int badGuests)
    {
        await using var db = _fixture.CreateContext();
        var customer = new Customer { Name = "Check", Email = "check@example.com", Phone = "9000000077" };
        db.Customers.Add(customer);
        await db.SaveChangesAsync();

        db.Bookings.Add(new Booking
        {
            BookingReference = $"BMC-TEST-{Guid.NewGuid():N}"[..20],
            CustomerId = customer.CustomerId,
            PackageId = 1,
            EventType = "Other",
            EventDate = DateOnly.FromDateTime(DateTime.Today.AddDays(5)),
            Guests = badGuests,
            Address = "Test Venue",
            Status = BookingStatus.Pending
        });

        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }

    [Fact]
    public async Task SearchFilterPaging_AndDashboardCounts_WorkAgainstSqlServer()
    {
        await using var db = _fixture.CreateContext();
        var svc = new BookingService(db, new BookingReferenceGenerator());

        await svc.CreateBookingAsync(new BookingCreateViewModel
        {
            Name = "Filter User",
            Email = "filter@example.com",
            Phone = "9000000066",
            EventType = "Wedding",
            EventDate = DateOnly.FromDateTime(DateTime.Today.AddDays(12)),
            Guests = 200,
            PackageId = 2,
            Address = "Garden Venue"
        });

        var page = await svc.GetBookingsAsync(new BookingFilterViewModel
        {
            Search = "Filter",
            Status = BookingStatus.Pending
        });

        Assert.Equal(1, page.TotalCount);

        var stats = await svc.GetDashboardStatsAsync();
        Assert.True(stats.TotalBookings >= 1);
        Assert.True(stats.PendingBookings >= 1);
    }
}
