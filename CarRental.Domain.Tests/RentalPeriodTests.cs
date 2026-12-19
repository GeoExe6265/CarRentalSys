using Xunit;

namespace CarRental.Domain.Tests;

public class RentalPeriodTests
{
    private static readonly DateTime startDate = new(2026, 12, 1);

    [Fact]
    public void Create_WithValidDates_Succeeds()
    {
        var period = new RentalPeriod(startDate, startDate.AddDays(3));
        Assert.Equal(startDate, period.Start);
        Assert.Equal(startDate.AddDays(3), period.End);
    }

    [Fact]
    public void Create_WhenEndEqualsStart_Throws()
    {
        Assert.Throws<DomainException>(() => new RentalPeriod(startDate, startDate));
    }

    [Fact]
    public void Create_WhenEndBeforeStart_Throws()
    {
        Assert.Throws<DomainException>(() => new RentalPeriod(startDate, startDate.AddDays(-1)));
    }

    [Theory]
    [InlineData(1, 1)]
    [InlineData(3, 3)]
    [InlineData(10, 10)]
    public void GetDays_ReturnsNumberOfDays(int days, int expected)
    {
        var period = new RentalPeriod(startDate, startDate.AddDays(days));
        Assert.Equal(expected, period.GetDays());
    }

    [Fact]
    public void GetDays_PartialDayCountsAsFull()
    {
        var period = new RentalPeriod(startDate, startDate.AddDays(1).AddHours(2));
        Assert.Equal(2, period.GetDays());
    }

    [Fact]
    public void GetDays_OneTickPastWholeDays_CountsAnotherDay()
    {
        var period = new RentalPeriod(startDate, startDate.AddDays(10_000).AddTicks(1));
        Assert.Equal(10_001, period.GetDays());
    }

    [Fact]
    public void Overlaps_ReturnsTrue_WhenPeriodsIntersect()
    {
        var firstPeriod = new RentalPeriod(startDate, startDate.AddDays(5));
        var secondPeriod = new RentalPeriod(startDate.AddDays(3), startDate.AddDays(8));
        Assert.True(firstPeriod.Overlaps(secondPeriod));
        Assert.True(secondPeriod.Overlaps(firstPeriod));
    }

    [Fact]
    public void Overlaps_ReturnsTrue_WhenOnePeriodContainsAnother()
    {
        var outer = new RentalPeriod(startDate, startDate.AddDays(10));
        var inner = new RentalPeriod(startDate.AddDays(2), startDate.AddDays(4));
        Assert.True(outer.Overlaps(inner));
    }

    [Fact]
    public void Overlaps_ReturnsFalse_WhenPeriodsDoNotIntersect()
    {
        var firstPeriod = new RentalPeriod(startDate, startDate.AddDays(2));
        var secondPeriod = new RentalPeriod(startDate.AddDays(5), startDate.AddDays(7));
        Assert.False(firstPeriod.Overlaps(secondPeriod));
    }

    [Fact]
    public void Overlaps_ReturnsFalse_WhenPeriodsOnlyTouch()
    {
        var firstPeriod = new RentalPeriod(startDate, startDate.AddDays(2));
        var secondPeriod = new RentalPeriod(startDate.AddDays(2), startDate.AddDays(4));
        Assert.False(firstPeriod.Overlaps(secondPeriod));
    }

    [Fact]
    public void Periods_WithSameDates_AreEqual()
    {
        Assert.Equal(new RentalPeriod(startDate, startDate.AddDays(2)), new RentalPeriod(startDate, startDate.AddDays(2)));
    }
}
