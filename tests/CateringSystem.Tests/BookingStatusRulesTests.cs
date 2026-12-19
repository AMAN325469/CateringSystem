using CateringSystem.Models;
using CateringSystem.Services;

namespace CateringSystem.Tests;

public class BookingStatusRulesTests
{
    [Theory]
    [InlineData(BookingStatus.Pending, BookingStatus.Confirmed, true)]
    [InlineData(BookingStatus.Pending, BookingStatus.Rejected, true)]
    [InlineData(BookingStatus.Confirmed, BookingStatus.Completed, true)]
    [InlineData(BookingStatus.Confirmed, BookingStatus.Rejected, true)]
    [InlineData(BookingStatus.Pending, BookingStatus.Completed, false)]
    [InlineData(BookingStatus.Pending, BookingStatus.Pending, false)]
    [InlineData(BookingStatus.Confirmed, BookingStatus.Pending, false)]
    [InlineData(BookingStatus.Confirmed, BookingStatus.Confirmed, false)]
    [InlineData(BookingStatus.Rejected, BookingStatus.Pending, false)]
    [InlineData(BookingStatus.Rejected, BookingStatus.Confirmed, false)]
    [InlineData(BookingStatus.Rejected, BookingStatus.Completed, false)]
    [InlineData(BookingStatus.Completed, BookingStatus.Pending, false)]
    [InlineData(BookingStatus.Completed, BookingStatus.Confirmed, false)]
    [InlineData(BookingStatus.Completed, BookingStatus.Rejected, false)]
    public void CanTransition_MatchesDomainMatrix(BookingStatus from, BookingStatus to, bool expected)
    {
        Assert.Equal(expected, BookingStatusRules.CanTransition(from, to));
    }

    [Fact]
    public void GetAllowedNextStatuses_ReturnsExpectedOptions()
    {
        Assert.Equal([BookingStatus.Confirmed, BookingStatus.Rejected],
            BookingStatusRules.GetAllowedNextStatuses(BookingStatus.Pending));
        Assert.Equal([BookingStatus.Completed, BookingStatus.Rejected],
            BookingStatusRules.GetAllowedNextStatuses(BookingStatus.Confirmed));
        Assert.Empty(BookingStatusRules.GetAllowedNextStatuses(BookingStatus.Rejected));
        Assert.Empty(BookingStatusRules.GetAllowedNextStatuses(BookingStatus.Completed));
    }
}
