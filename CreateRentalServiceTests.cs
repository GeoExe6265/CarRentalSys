using CarRental.Domain;
using Xunit;

namespace CarRental.Application.Tests;

public sealed class CreateRentalServiceTests
{
    private const int carId = 1;
    private static readonly DateTime start = new(2026, 12, 1);
    private static readonly CreateRentalRequest request = new("user-1", carId, start, start.AddHours(26));

    private readonly Car car = new(carId, "Toyota", "Camry", 2022, 50m);
    private readonly RentalRepositoryStub rentalRepository = new();

    [Fact]
    public void Create_ForAvailableCar_ReturnsAndSavesRental()
    {
        var service = new CreateRentalService(new CarRepositoryStub(car), rentalRepository);

        var rental = service.Create(request);

        Assert.True(rental.Id > 0);
        Assert.Equal(request.CarId, rental.CarId);
        Assert.Equal(request.UserId, rental.UserId);
        Assert.Equal(request.Start, rental.Period.Start);
        Assert.Equal(request.End, rental.Period.End);
        Assert.Equal(RentalStatus.Created, rental.Status);
        Assert.Equal(100m, rental.TotalPrice);
        Assert.Same(rental, Assert.Single(rentalRepository.AddedRentals));
    }

    [Fact]
    public void Create_WhenCarIsMissing_Throws()
    {
        var service = new CreateRentalService(new CarRepositoryStub(null), rentalRepository);

        Assert.Throws<KeyNotFoundException>(() => service.Create(request));
        Assert.Empty(rentalRepository.AddedRentals);
    }

    [Fact]
    public void Create_WhenCarCannotBeRented_Throws()
    {
        car.SendToMaintenance();
        var service = new CreateRentalService(new CarRepositoryStub(car), rentalRepository);

        Assert.Throws<InvalidOperationException>(() => service.Create(request));
        Assert.Empty(rentalRepository.AddedRentals);
    }

    [Fact]
    public void Create_WhenPeriodIsInvalid_ThrowsDomainException()
    {
        var service = new CreateRentalService(new CarRepositoryStub(car), rentalRepository);

        Assert.Throws<DomainException>(() => service.Create(request with { End = start }));
        Assert.Empty(rentalRepository.AddedRentals);
    }

    [Theory]
    [InlineData(RentalStatus.Created)]
    [InlineData(RentalStatus.Active)]
    public void Create_WhenBlockingRentalOverlaps_Throws(RentalStatus status)
    {
        rentalRepository.ExistingRentals.Add(CreateExistingRental(status, start.AddHours(-1)));
        var service = new CreateRentalService(new CarRepositoryStub(car), rentalRepository);

        Assert.Throws<InvalidOperationException>(() => service.Create(request));
        Assert.Empty(rentalRepository.AddedRentals);
    }

    [Theory]
    [InlineData(RentalStatus.Completed, -1)]
    [InlineData(RentalStatus.Cancelled, -1)]
    [InlineData(RentalStatus.Created, -24)]
    [InlineData(RentalStatus.Active, -24)]
    public void Create_WhenExistingRentalDoesNotBlock_SavesRental(RentalStatus status, int startOffsetHours)
    {
        rentalRepository.ExistingRentals.Add(CreateExistingRental(status, start.AddHours(startOffsetHours)));
        var service = new CreateRentalService(new CarRepositoryStub(car), rentalRepository);

        var rental = service.Create(request);

        Assert.Same(rental, Assert.Single(rentalRepository.AddedRentals));
    }

    [Fact]
    public void Create_ForDifferentPeriods_AssignsDistinctPositiveIds()
    {
        var service = new CreateRentalService(new CarRepositoryStub(car), rentalRepository);
        var firstRental = service.Create(request);
        var secondRental = service.Create(request with { Start = request.End, End = request.End.AddDays(1) });

        Assert.True(firstRental.Id > 0);
        Assert.True(secondRental.Id > 0);
        Assert.NotEqual(firstRental.Id, secondRental.Id);
    }

    private Rental CreateExistingRental(RentalStatus status, DateTime existingStart)
    {
        var id = rentalRepository.GetNextId();
        var period = new RentalPeriod(existingStart, existingStart.AddDays(1));
        var rental = new Rental(id, "another-user", carId, period, 50m);

        if (status is RentalStatus.Active or RentalStatus.Completed)
            rental.Start();

        if (status == RentalStatus.Completed)
            rental.Complete();

        if (status == RentalStatus.Cancelled)
            rental.Cancel();

        return rental;
    }

    private sealed class CarRepositoryStub(Car? car) : ICarRepository
    {
        public IReadOnlyCollection<Car> GetAll() => car is null ? [] : [car];

        public Car? GetById(int requestedCarId) => car?.Id == requestedCarId ? car : null;
    }

    private sealed class RentalRepositoryStub : IRentalRepository
    {
        public List<Rental> ExistingRentals { get; } = [];
        public List<Rental> AddedRentals { get; } = [];

        private int lastRentalId;

        public IReadOnlyCollection<Rental> GetAll() => ExistingRentals.Concat(AddedRentals).ToArray();

        public Rental? GetById(int rentalId) => GetAll().FirstOrDefault(rental => rental.Id == rentalId);

        public IReadOnlyCollection<Rental> GetByCarId(int requestedCarId) =>
            GetAll().Where(rental => rental.CarId == requestedCarId).ToArray();

        public int GetNextId() => ++lastRentalId;

        public void Add(Rental rental) => AddedRentals.Add(rental);
    }
}
