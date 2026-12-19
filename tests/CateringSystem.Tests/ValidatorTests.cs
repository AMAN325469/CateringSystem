using System.ComponentModel.DataAnnotations;
using CateringSystem.ViewModels;

namespace CateringSystem.Tests;

public class ValidatorTests
{
    private static IList<ValidationResult> ValidateModel(object model)
    {
        var results = new List<ValidationResult>();
        var context = new ValidationContext(model);
        Validator.TryValidateObject(model, context, results, validateAllProperties: true);
        return results;
    }

    [Fact]
    public void BookingCreateViewModel_ValidModel_PassesValidation()
    {
        var vm = new BookingCreateViewModel
        {
            Name = "Aarav Sharma",
            Email = "aarav@example.com",
            Phone = "9876543210",
            EventType = "Wedding",
            EventDate = DateOnly.FromDateTime(DateTime.Today.AddDays(7)),
            Guests = 150,
            PackageId = 2,
            Address = "Royal Banquet Hall, Ghaziabad"
        };

        Assert.Empty(ValidateModel(vm));
    }

    [Theory]
    [InlineData("12345")]
    [InlineData("abcdefghij")]
    [InlineData("98765432101")]
    public void BookingCreateViewModel_InvalidPhone_Fails(string phone)
    {
        var vm = new BookingCreateViewModel
        {
            Name = "Aarav Sharma",
            Email = "aarav@example.com",
            Phone = phone,
            EventType = "Wedding",
            EventDate = DateOnly.FromDateTime(DateTime.Today.AddDays(1)),
            Guests = 100,
            PackageId = 1,
            Address = "Venue Address 123"
        };

        var errors = ValidateModel(vm);
        Assert.Contains(errors, e => e.MemberNames.Contains(nameof(BookingCreateViewModel.Phone)));
    }

    [Theory]
    [InlineData(9)]
    [InlineData(5001)]
    public void BookingCreateViewModel_GuestsOutOfRange_Fails(int guests)
    {
        var vm = new BookingCreateViewModel
        {
            Name = "Aarav Sharma",
            Email = "aarav@example.com",
            Phone = "9876543210",
            EventType = "Wedding",
            EventDate = DateOnly.FromDateTime(DateTime.Today.AddDays(1)),
            Guests = guests,
            PackageId = 1,
            Address = "Venue Address 123"
        };

        var errors = ValidateModel(vm);
        Assert.Contains(errors, e => e.MemberNames.Contains(nameof(BookingCreateViewModel.Guests)));
    }

    [Fact]
    public void BookingCreateViewModel_PastDate_Fails()
    {
        var vm = new BookingCreateViewModel
        {
            Name = "Aarav Sharma",
            Email = "aarav@example.com",
            Phone = "9876543210",
            EventType = "Wedding",
            EventDate = DateOnly.FromDateTime(DateTime.Today.AddDays(-1)),
            Guests = 50,
            PackageId = 1,
            Address = "Venue Address 123"
        };

        var errors = ValidateModel(vm);
        Assert.Contains(errors, e => e.MemberNames.Contains(nameof(BookingCreateViewModel.EventDate)));
    }

    [Fact]
    public void PackageFormViewModel_MaxGuestsLessThanMinGuests_Fails()
    {
        var vm = new PackageFormViewModel
        {
            PackageName = "Custom",
            Description = "Starter, Main, Dessert",
            Price = 500m,
            MinGuests = 200,
            MaxGuests = 100
        };

        var errors = ValidateModel(vm);
        Assert.Contains(errors, e => e.MemberNames.Contains(nameof(PackageFormViewModel.MaxGuests)));
    }
}
