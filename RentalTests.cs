using Xunit;

namespace CarRental.Domain.Tests;

public class RentalTests
{
    [Fact]
    public void NewRental_HasCreatedStatus()
    {
        var rental = CreateRental();
        Assert.Equal(RentalStatus.Created, rental.Status);
        Assert.Equal(150m, rental.TotalPrice);
    }

    [Fact]
    public void Cancel_ChangesStatusToCancelled()
    {
        var rental = CreateRental();
        rental.Cancel();
        Assert.Equal(RentalStatus.Cancelled, rental.Status);
    }

    [Fact]
    public void Cancel_ActiveRental_Succeeds()
    {
        var rental = CreateRental();
        rental.Start();
        rental.Cancel();
        Assert.Equal(RentalStatus.Cancelled, rental.Status);
    }

    [Fact]
    public void Cancel_CompletedRental_Throws()
    {
        var rental = CreateRental();
        rental.Start();
        rental.Complete();
        Assert.Throws<DomainException>(() => rental.Cancel());
    }

    [Fact]
    public void Cancel_AlreadyCancelled_Throws()
    {
        var rental = CreateRental();
        rental.Cancel();
        Assert.Throws<DomainException>(() => rental.Cancel());
    }

    [Fact]
    public void Start_FromCreated_MakesActive()
    {
        var rental = CreateRental();
        rental.Start();
        Assert.Equal(RentalStatus.Active, rental.Status);
    }

    [Fact]
    public void Start_FromCancelled_Throws()
    {
        var rental = CreateRental();
        rental.Cancel();
        Assert.Throws<DomainException>(() => rental.Start());
    }

    [Fact]
    public void Complete_FromActive_MakesCompleted()
    {
        var rental = CreateRental();
        rental.Start();
        rental.Complete();
        Assert.Equal(RentalStatus.Completed, rental.Status);
    }

    [Fact]
    public void Complete_FromCreated_Throws()
    {
        var rental = CreateRental();
        Assert.Throws<DomainException>(() => rental.Complete());
    }

    [Fact]
    public void Create_WithoutUser_Throws()
    {
        var start = new DateTime(2026, 12, 1);
        Assert.Throws<DomainException>(() =>
            new Rental(1, "", 1, new RentalPeriod(start, start.AddDays(1)), 10m));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Start_WhenAlreadyStarted_Throws(bool isCompleted)
    {
        var rental = CreateRental();
        rental.Start();
        if (isCompleted)
            rental.Complete();

        var expectedStatus = rental.Status;
        Assert.Throws<DomainException>(() => rental.Start());
        Assert.Equal(expectedStatus, rental.Status);
    }

    [Fact]
    public void Complete_FromCancelled_Throws()
    {
        var rental = CreateRental();
        rental.Cancel();
        Assert.Throws<DomainException>(() => rental.Complete());
        Assert.Equal(RentalStatus.Cancelled, rental.Status);
    }

    [Fact]
    public void Complete_FromCompleted_Throws()
    {
        var rental = CreateRental();
        rental.Start();
        rental.Complete();
        Assert.Throws<DomainException>(() => rental.Complete());
        Assert.Equal(RentalStatus.Completed, rental.Status);
    }

    [Fact]
    public void Create_WithPositiveId_SetsId()
    {
        var start = new DateTime(2026, 12, 1);
        var period = new RentalPeriod(start, start.AddDays(1));
        var rental = new Rental(17, "user-1", 1, period, 50m);

        Assert.Equal(17, rental.Id);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Create_WithInvalidId_Throws(int id)
    {
        var start = new DateTime(2026, 12, 1);
        var period = new RentalPeriod(start, start.AddDays(1));

        Assert.Throws<DomainException>(() => new Rental(id, "user-1", 1, period, 50m));
    }

    private static Rental CreateRental()
    {
        var start = new DateTime(2026, 12, 1);
        return new Rental(1, "user-1", 1, new RentalPeriod(start, start.AddDays(3)), 150m);
    }
}
