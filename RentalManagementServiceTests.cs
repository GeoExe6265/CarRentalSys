using CarRental.Domain;
using CarRental.Infrastructure;
using Xunit;

namespace CarRental.Application.Tests;

public sealed class RentalManagementServiceTests
{
    private readonly InMemoryRentalRepository rentalRepository = new();
    private readonly RentalManagementService managementService;

    public RentalManagementServiceTests()
    {
        managementService = new RentalManagementService(rentalRepository);
    }

    [Fact]
    public void GetAllRentals_ReturnsAllStoredRentals()
    {
        var firstRental = AddRental(carId: 1);
        var secondRental = AddRental(carId: 2);

        var rentals = managementService.GetAllRentals();

        Assert.Equal(2, rentals.Count);
        Assert.Contains(firstRental, rentals);
        Assert.Contains(secondRental, rentals);
    }

    [Fact]
    public void GetAllRentals_WhenRepositoryIsEmpty_ReturnsEmptyCollection()
    {
        Assert.Empty(managementService.GetAllRentals());
    }

    [Fact]
    public void GetRentalById_WhenRentalExists_ReturnsMatchingRental()
    {
        var firstRental = AddRental();
        var secondRental = AddRental();

        Assert.Same(firstRental, managementService.GetRentalById(firstRental.Id));
        Assert.Same(secondRental, managementService.GetRentalById(secondRental.Id));
    }

    [Fact]
    public void GetRentalById_WhenRentalIsMissing_Throws()
    {
        Assert.Throws<KeyNotFoundException>(() => managementService.GetRentalById(999));
    }

    [Fact]
    public void StartRental_WhenCreated_StoresAndReturnsActiveRental()
    {
        var rental = AddRental();

        var updatedRental = managementService.StartRental(rental.Id);

        Assert.Equal(RentalStatus.Active, updatedRental.Status);
        Assert.Equal(RentalStatus.Active, managementService.GetRentalById(rental.Id).Status);
    }

    [Fact]
    public void CompleteRental_WhenActive_StoresAndReturnsCompletedRental()
    {
        var rental = AddRental();
        rental.Start();

        var updatedRental = managementService.CompleteRental(rental.Id);

        Assert.Equal(RentalStatus.Completed, updatedRental.Status);
        Assert.Equal(RentalStatus.Completed, managementService.GetRentalById(rental.Id).Status);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CancelRental_WhenCreatedOrActive_StoresAndReturnsCancelledRental(bool isActive)
    {
        var rental = AddRental();
        if (isActive)
            rental.Start();

        var updatedRental = managementService.CancelRental(rental.Id);

        Assert.Equal(RentalStatus.Cancelled, updatedRental.Status);
        Assert.Equal(RentalStatus.Cancelled, managementService.GetRentalById(rental.Id).Status);
    }

    [Fact]
    public void CompleteRental_WhenCreated_ThrowsAndPreservesStatus()
    {
        var rental = AddRental();

        Assert.Throws<DomainException>(() => managementService.CompleteRental(rental.Id));
        Assert.Equal(RentalStatus.Created, managementService.GetRentalById(rental.Id).Status);
    }

    [Fact]
    public void ChangeRentalStatus_WhenRentalIsMissing_Throws()
    {
        Assert.Throws<KeyNotFoundException>(() => managementService.StartRental(999));
        Assert.Throws<KeyNotFoundException>(() => managementService.CompleteRental(999));
        Assert.Throws<KeyNotFoundException>(() => managementService.CancelRental(999));
    }

    private Rental AddRental(int carId = 1)
    {
        var start = new DateTime(2027, 1, 10);
        var period = new RentalPeriod(start, start.AddDays(1));
        var rental = new Rental(rentalRepository.GetNextId(), "demo-user", carId, period, 50m);
        rentalRepository.Add(rental);
        return rental;
    }
}
